using AutoMapper;
using Data.DbContext;
using Data.Enums;
using Data.Models;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.Subscriptions;
using Infrastructre.Extensions;
using Infrastructre.Projections;
using Infrastructre.Services.ApiServices.PaymentServices;
using Infrastructre.Services.ApiServices.StudentProfileService;
using Infrastructre.Services.FileService;
using Infrastructre.Services.NotificationService;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Infrastructre.Services.ApiServices.SubscriptionService
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileService _fileService;
        private readonly IStudentProfileService _studentProfileService;
        private readonly IMapper _mapper;
        private readonly IPaymentProcessor _paymentProcessor;
        private readonly INotificationService _notificationService;

        public SubscriptionService(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext dbContext,
            IFileService fileService,
            IStudentProfileService studentProfileService,
            IMapper mapper,
            IPaymentProcessor paymentProcessor,
            INotificationService notificationService)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _fileService = fileService;
            _studentProfileService = studentProfileService;
            _mapper = mapper;
            _paymentProcessor = paymentProcessor;
            _notificationService = notificationService;
        }

        public async Task<Result<string>> PayWithCardAsync(string userId, int courseId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            int? studentProfileId = await _studentProfileService.GetStudentProfileIdAsync(int.Parse(userId));

            if (user == null || studentProfileId == null)
                return Result<string>.Fail(ApiResources.UserNotFound,
                  (int)HttpStatusCode.NotFound);

            var course = await _dbContext.Courses.FindAsync(courseId);

            if (course == null)
                return Result<string>.Fail(
                    ApiResources.NotFound, (int)HttpStatusCode.NotFound);

            var subscription = await _dbContext.Subscriptions
                .FirstOrDefaultAsync(s =>
                s.StudentProfileId == studentProfileId
                && s.CourseId == courseId);

            if (subscription == null)
            {
                subscription = new Subscription
                {
                    StudentProfileId = studentProfileId.Value,
                    CourseId = courseId,
                    SubscriptionStatus = SubscriptionStatus.PendingPayment,
                    DateCreated = DateTime.UtcNow
                };

                _dbContext.Subscriptions.Add(subscription);

                await _dbContext.SaveChangesAsync();
            }
            else if (subscription.SubscriptionStatus == SubscriptionStatus.Active)
            {
                return Result<string>
                    .Fail(ApiResources.AlreadySubscribed, (int)HttpStatusCode.BadRequest);
            }

            var gatewayPaymentResult = await _paymentProcessor
                .ProcessPaymentAsync(course, user);

            if (!gatewayPaymentResult.Success)
            {
                _dbContext.Payments.Add(new Payment
                {
                    SubscriptionId = subscription.Id,
                    Amount = course.Price,
                    PaymentCurrency = "ILS",
                    Method = PaymentMethod.Lahza,
                    PaymentStatus = PaymentStatus.Failed,
                    PaymentDate = null,
                });

                await _dbContext.SaveChangesAsync();

                return Result<string>.Fail(
                    gatewayPaymentResult.Message ?? ApiResources.PaymentFailed,
                    (int)HttpStatusCode.BadRequest);
            }

            _dbContext.Payments.Add(new Payment
            {
                SubscriptionId = subscription.Id,
                Amount = course.Price,
                PaymentCurrency = "ILS",
                Method = PaymentMethod.Lahza,
                PaymentStatus = gatewayPaymentResult.PaymentStatus,
                PaymentDate = null,
                GatewayTransactionId = gatewayPaymentResult.GatewayReference,
                GatewayReference = gatewayPaymentResult.GatewayReference,
                GatewayRedirectUrl = gatewayPaymentResult.GatewayRedirectUrl,
            });

            await _dbContext.SaveChangesAsync();

            return Result<string>.Success(gatewayPaymentResult.GatewayRedirectUrl ?? "-");
        }

        public async Task<Result<bool>> ConfirmSuccessfulCardPaymentAsync(string userId, int courseId, string lahzaReference)
        {
            var studentProfile = await _dbContext.StudentProfiles
                .Include(sp => sp.UserDevice)
                .FirstOrDefaultAsync(sp => sp.ApplicationUserId == int.Parse(userId));

            if (studentProfile == null)
                return Result<bool>.Fail(ApiResources.UserNotFound,
                  (int)HttpStatusCode.NotFound);

            var subscription = await _dbContext.Subscriptions
                .Include(s => s.Payments)
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s =>
                    s.StudentProfileId == studentProfile.Id &&
                    s.CourseId == courseId);

            if (subscription == null)
                return Result<bool>.Fail("Subscription not found");

            // Find pending payment with matching Lahza reference
            var payment = subscription.Payments
                .Where(p => p.GatewayReference == lahzaReference)
                .OrderByDescending(sp => sp.DateCreated)
                .FirstOrDefault();

            if (payment == null)
                return Result<bool>.Fail("Matching payment not found");

            // Mark payment as Paid
            payment.PaymentStatus = PaymentStatus.Paid;
            payment.PaymentDate = DateTime.UtcNow;
            payment.Method = PaymentMethod.Lahza;
            payment.GatewayReference = lahzaReference;

            // Mark subscription as Active
            subscription.SubscriptionStatus = SubscriptionStatus.Active;
            subscription.ActivateSubscriptionDate = DateTime.UtcNow;
            subscription.ExpiryDate = DateTime.UtcNow.AddMonths(subscription.Course.DurationInMonths);

            await _dbContext.SaveChangesAsync();

            await _notificationService
                .SubscribeStudentToCourseTopicAsync(
                studentProfile.UserDevice?.FCMToken,
                courseId);

            await _notificationService
                .SendFcmToStudentAsync(studentProfile.Id,
                ApiResources.NewSubscription,
                string.Format(ApiResources.SubscriptionToCourseActivated, subscription.Course.Name),
                NotificationType.SubscriptionActivated,
                dataId: courseId);

            return Result<bool>.Success(true);
        }

        public async Task<Result<string>> PayWithUploadPaymentProofAsync(string userId, int courseId, IFormFile file)
        {
            int? studentProfileId = await _studentProfileService.GetStudentProfileIdAsync(int.Parse(userId));

            if (studentProfileId == null)
                return Result<string>.Fail(ApiResources.UserNotFound,
                  (int)HttpStatusCode.NotFound);

            var course = await _dbContext.Courses.FindAsync(courseId);

            if (course == null)
                return Result<string>.Fail(
                    ApiResources.NotFound, (int)HttpStatusCode.NotFound);

            var subscription = await _dbContext.Subscriptions
                .FirstOrDefaultAsync(s => s.StudentProfileId == studentProfileId
                && s.CourseId == courseId);

            if (subscription == null)
            {
                subscription = new Subscription
                {
                    StudentProfileId = studentProfileId.Value,
                    CourseId = courseId,
                    SubscriptionStatus = SubscriptionStatus.PendingPayment,
                    DateCreated = DateTime.UtcNow
                };

                _dbContext.Subscriptions.Add(subscription);

                await _dbContext.SaveChangesAsync();
            }
            else if (subscription.SubscriptionStatus == SubscriptionStatus.Active)
            {
                return Result<string>
                    .Fail(ApiResources.AlreadySubscribed, (int)HttpStatusCode.BadRequest);
            }

            var relativeFilePath = await _fileService
                .SaveFileAsync(file, "payments_proofs", subscription.Id.ToString());

            var payment = new Payment
            {
                SubscriptionId = subscription.Id,
                Method = PaymentMethod.LocalBankTransfer,
                PaymentStatus = PaymentStatus.AwaitingReview,
                Amount = subscription.Course.Price,
                PaymentCurrency = "ILS",
                PaymentDate = null,
                PaymentProofPath = relativeFilePath,
            };

            _dbContext.Payments.Add(payment);

            await _dbContext.SaveChangesAsync();

            await _notificationService
                .SendFcmToStudentAsync(studentProfileId.Value,
                ApiResources.NewPayment,
                ApiResources.PaymentProofUploaded,
                NotificationType.NewPayement);

            return Result<string>.Success(ApiResources.PaymentProofUploaded);
        }

        public async Task<Result<bool>> CheckHasAccessToThisCourse(string userId, int courseId)
        {
            int? studentProfileId = await _studentProfileService.GetStudentProfileIdAsync(int.Parse(userId));

            if (studentProfileId == null)
                return Result<bool>.Fail(ApiResources.UserNotFound,
                  (int)HttpStatusCode.NotFound);

            var hasAccess = await _dbContext.Subscriptions
                .AsNoTracking()
                .AnyAsync(s => s.StudentProfileId == studentProfileId
                            && s.CourseId == courseId
                            && s.SubscriptionStatus == SubscriptionStatus.Active
                            && (!s.ExpiryDate.HasValue || s.ExpiryDate > DateTime.UtcNow));

            return Result<bool>.Success(hasAccess);
        }

        //public async Task<Result<List<LightSubscriptionDto>>> GetStudentSubscriptionsAsync(string userId, string? searchKeyword)
        //{
        //    int? studentProfileId = await _studentProfileService.GetStudentProfileIdAsync(int.Parse(userId));

        //    if (studentProfileId == null)
        //        return Result<List<LightSubscriptionDto>>.Fail(ApiResources.UserNotFound,
        //          (int)HttpStatusCode.NotFound);

        //    List<LightSubscriptionDto> results = await _dbContext.Subscriptions
        //        .AsNoTracking()
        //        .AsSplitQuery()
        //        .Where(s => s.StudentProfileId == studentProfileId)
        //        .WhereIf(!string.IsNullOrWhiteSpace(searchKeyword),
        //            s => EF.Functions.Like(s.Course.Name, $"%{searchKeyword}%")
        //              || EF.Functions.Like(s.Course.TeacherName, $"%{searchKeyword}%"))
        //        .Select(SubscriptionProjections.LightSubscriptionProjection(studentProfileId))
        //        .ToListAsync();

        //    return Result<List<LightSubscriptionDto>>.Success(results);
        //}

        public async Task<Result<object>> GetStudentSubscriptionsAsync(string userId, string? searchKeyword)
        {
            int? studentProfileId = await _studentProfileService.GetStudentProfileIdAsync(int.Parse(userId));

            if (studentProfileId == null)
                return Result<object>.Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            var results = await _dbContext.Subscriptions
                .AsNoTracking()
                .AsSplitQuery()
                .Where(s => s.StudentProfileId == studentProfileId)
                .WhereIf(!string.IsNullOrWhiteSpace(searchKeyword),
                    s => EF.Functions.Like(s.Course.Name, $"%{searchKeyword}%") ||
                         EF.Functions.Like(s.Course.TeacherProfile.ApplicationUser.FullName, $"%{searchKeyword}%"))
                .Select(SubscriptionProjections.LightSubscriptionProjection(studentProfileId))
                .ToListAsync();

            var isPaymentEnabled = await _dbContext.BankAccountInfo
                .Select(b => b.IsPaymentEnabled)
                .FirstOrDefaultAsync();

            var result = new
            {
                items = results,
                isPaymentEnabled
            };

            return Result<object>.Success(result);
        }


        public async Task<Result<bool>> MarkContentAsCompletedAsync(string userId, int contentId)
        {
            int? studentProfileId = await _studentProfileService.GetStudentProfileIdAsync(int.Parse(userId));

            if (studentProfileId == null)
                return Result<bool>.Fail(ApiResources.UserNotFound,
                  (int)HttpStatusCode.NotFound);

            var existing = await _dbContext.StudentContentProgresses
                .FindAsync(studentProfileId, contentId);

            if (existing == null)
            {
                _dbContext.StudentContentProgresses.Add(new StudentContentProgress
                {
                    StudentProfileId = studentProfileId.Value,
                    ContentId = contentId,
                    IsCompleted = true
                });
            }
            else
            {
                existing.IsCompleted = !existing.IsCompleted;

                _dbContext.StudentContentProgresses.Update(existing);
            }

            await _dbContext.SaveChangesAsync();

            return Result<bool>.Success(true);
        }
    }
}
