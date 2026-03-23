using AutoMapper;
using Data.DbContext;
using Data.Enums;
using Data.Models;
using Infrastructre.Dtos.Payments;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Subscriptions;
using Infrastructre.Extensions;
using Infrastructre.MvcResources;
using Infrastructre.Services.NotificationService;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace Infrastructre.Services.MvcServices.Subscriptions
{
    public class SubscriptionsService : ISubscriptionsService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;

        public SubscriptionsService(
            ApplicationDbContext dbContext,
            IMapper mapper,
            INotificationService notificationService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _notificationService = notificationService;
        }

        public async Task<PagedResultDto<List<SubscriptionDto>>> GetAllAsync(PagedResultRequestDto<SubscriptionDto> input)
        {
            var subscriptionsQuery = _dbContext.Subscriptions
                .Include(s => s.StudentProfile).ThenInclude(sp => sp.ApplicationUser)
                .Include(s => s.Course).ThenInclude(s => s.Category)
                .Include(s => s.Payments)
                .AsQueryable();

            subscriptionsQuery = subscriptionsQuery
                .WhereIf(!string.IsNullOrWhiteSpace(input.SearchValue.Keyword),
                    s => s.StudentProfile.ApplicationUser.FullName.Contains(input.SearchValue.Keyword) ||
                         s.StudentProfile.ApplicationUser.PhoneNumber.Contains(input.SearchValue.Keyword) ||
                         s.Course.Name.Contains(input.SearchValue.Keyword) ||
                         s.Course.Category.Name.Contains(input.SearchValue.Keyword))
                .WhereIf(input.SearchValue.SubscriptionStatus >= 0,
                    s => s.SubscriptionStatus == input.SearchValue.SubscriptionStatus)
                .WhereIf(input.SearchValue.CourseId > 0,
                    s => s.CourseId == input.SearchValue.CourseId)
                .WhereIf(input.SearchValue.StudentProfileId > 0,
                    s => s.StudentProfileId == input.SearchValue.StudentProfileId);

            // Apply DB sorting only for columns that exist in the database (exclude computed fields).
            if (!string.IsNullOrEmpty(input.SortColumn) && 
                !string.IsNullOrEmpty(input.SortColumnDirection) &&
                input.SortColumn != "MainPaymentMethod" && 
                input.SortColumn != "MainPaymentStatus")
            {
                subscriptionsQuery = subscriptionsQuery.OrderBy($"{input.SortColumn} {input.SortColumnDirection}");
            }

            // Fetch subscriptions from database without paging now
            var subscriptionList = await subscriptionsQuery.ToListAsync();

            // Convert to DTO and add basic payment information
            var dtoList = subscriptionList
                .Select(sub =>
                {
                    var mainPayment = GetMainPayment(sub);
                    var dto = _mapper.Map<SubscriptionDto>(sub);
                    dto.MainPaymentMethod = mainPayment?.Method;
                    dto.MainPaymentStatus = mainPayment?.PaymentStatus;
                    return dto;
                })
                .ToList();

            // Filtering by payment method (now done in memory before paging)
            if (input.SearchValue.MainPaymentMethod > 0)
            {
                dtoList = dtoList
                    .Where(dto => dto.MainPaymentMethod == input.SearchValue.MainPaymentMethod)
                    .ToList();
            }
            // Sort again in-memory only if sorting by MainPaymentMethod or MainPaymentStatus
            if (!string.IsNullOrEmpty(input.SortColumn) &&
                !string.IsNullOrEmpty(input.SortColumnDirection) &&
                (input.SortColumn == "MainPaymentMethod" || input.SortColumn == "MainPaymentStatus"))
            {
                var isDesc = input.SortColumnDirection.ToLower() == "desc";

                dtoList = input.SortColumn switch
                {
                    "MainPaymentMethod" => isDesc
                        ? dtoList.OrderByDescending(x => x.MainPaymentMethod).ToList()
                        : dtoList.OrderBy(x => x.MainPaymentMethod).ToList(),

                    "MainPaymentStatus" => isDesc
                        ? dtoList.OrderByDescending(x => x.MainPaymentStatus).ToList()
                        : dtoList.OrderBy(x => x.MainPaymentStatus).ToList(),

                    _ => dtoList
                };
            }

            return new PagedResultDto<List<SubscriptionDto>>
            {
                Data = dtoList.Skip(input.Skip).Take(input.PageSize).ToList(),
                TotalCount = dtoList.Count
            };
        }

        public async Task<List<CourseNameDto>> GetCoursesAsync()
        {
            return await _dbContext.Courses
                .Include(s => s.Category)
                .OrderBy(s => s.Category.Order)
                .Select(s => _mapper.Map<CourseNameDto>(s))
                .ToListAsync();
        }

        public async Task<SubscriptionDto?> GetDetailsAsync(int id)
        {
            var subscription = await _dbContext.Subscriptions
                .Include(s => s.StudentProfile)
                    .ThenInclude(sp => sp.ApplicationUser)
                .Include(s => s.Course)
                    .ThenInclude(sp => sp.Category)
                .Include(s => s.Payments)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subscription == null)
                return null;

            var dto = _mapper.Map<SubscriptionDto>(subscription);

            dto.Payments = subscription.Payments
                .OrderByDescending(p => p.PaymentDate ?? DateTime.MinValue)
                .Select(p => _mapper.Map<PaymentDto>(p))
                .ToList();

            return dto;
        }

        public async Task<PaymentDto?> GetPaymentBySubscriptionIdAsync(int subscriptionId)
        {
            var payment = await _dbContext.Payments
                .Include(p => p.Subscription)
                    .ThenInclude(s => s.Course)
                .Include(p => p.Subscription)
                    .ThenInclude(s => s.StudentProfile)
                        .ThenInclude(sp => sp.ApplicationUser)
                .Where(p => p.SubscriptionId == subscriptionId)
                .OrderByDescending(p => p.PaymentDate ?? p.DateCreated)
                .FirstOrDefaultAsync();

            if (payment == null)
                return null;

            return _mapper.Map<PaymentDto>(payment);
        }
        public async Task<PaymentDto?> GetPaymentByIdAsync(int paymentId)
        {
            var paymentQuery = _dbContext.Payments
                .Include(p => p.Subscription)
                    .ThenInclude(s => s.Course)
                        .ThenInclude(s => s.Category)
                .Include(p => p.Subscription)
                    .ThenInclude(s => s.StudentProfile)
                        .ThenInclude(sp => sp.ApplicationUser)
                .Where(p => p.Id == paymentId);

            var payment = await paymentQuery.FirstOrDefaultAsync();

            return payment == null ? null : _mapper.Map<PaymentDto>(payment);
        }

        public async Task<OperationResult> ConfirmPaymentAsync(int id)
        {
            var payment = await _dbContext.Payments
                .Include(p => p.Subscription)
                .ThenInclude(s => s.Course)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null || payment.Method.ToString() != "LocalBankTransfer")
                return OperationResult.Failure(Global.PaymentNotFound);

            if (payment.PaymentStatus != PaymentStatus.AwaitingReview && 
                payment.PaymentStatus != PaymentStatus.Rejected)
                return OperationResult.Failure(Global.PaymentCannotConfirmUnlessAwaitingReviewOrRejected);

            var studentProfile = await _dbContext.StudentProfiles
                .Include(sp => sp.UserDevice)
                .FirstOrDefaultAsync(sp => sp.Id == payment.Subscription.StudentProfileId);

            if (studentProfile == null)
                return OperationResult.Failure(Global.StudentNotFound);

            payment.PaymentStatus = PaymentStatus.Paid;
            payment.PaymentDate = DateTime.UtcNow;
            payment.Subscription.SubscriptionStatus = SubscriptionStatus.Active;
            payment.Subscription.ActivateSubscriptionDate = DateTime.UtcNow;
            payment.Subscription.ExpiryDate = DateTime.UtcNow.AddMonths(payment.Subscription.Course.DurationInMonths);

            _dbContext.Payments.Update(payment);
            await _dbContext.SaveChangesAsync();

            await _notificationService
                .SubscribeStudentToCourseTopicAsync(
                studentProfile.UserDevice?.FCMToken,
                payment.Subscription.Course.Id);

            await _notificationService
                .SendFcmToStudentAsync(
                studentProfile.Id,
                Global.Notif_NewSubscription,
                string.Format(Global.Notif_SubscriptionToCourseActivated, payment.Subscription.Course.Name),
                NotificationType.SubscriptionActivated,
                dataId: payment.Subscription.Course.Id);

            return OperationResult.Succeeded(Global.PaymentConfirmedSuccessfully);
        }

        public async Task<OperationResult> RejectPaymentAsync(int id)
        {
            var payment = await _dbContext.Payments
                .Include(p => p.Subscription)
                .ThenInclude(s => s.StudentProfile)
                .ThenInclude(sp => sp.ApplicationUser)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null || payment.Method.ToString() != "LocalBankTransfer")
                return OperationResult.Failure(Global.PaymentNotFound);

            if (payment.PaymentStatus != PaymentStatus.AwaitingReview 
                && payment.PaymentStatus != PaymentStatus.Paid)
                return OperationResult.Failure(Global.PaymentCannotRejectUnlessAwaitingReviewOrPaid);

            payment.PaymentStatus = PaymentStatus.Rejected;
            payment.Subscription.SubscriptionStatus = SubscriptionStatus.Rejected;

            _dbContext.Payments.Update(payment);
            await _dbContext.SaveChangesAsync();

            await _notificationService
                .SendFcmToStudentAsync(payment.Subscription.StudentProfileId,
                Global.Notif_PaymentRejected,
                Global.Notif_AdminRejectedYourPayment,
                NotificationType.PayementRejected);

            return OperationResult.Succeeded(Global.PaymentRejectedSuccessfully);
        }

        public async Task<OperationResult> ActivateSubscription(int id)
        {
            var subscription = await _dbContext.Subscriptions
                .Include(s => s.Course)
                .Include(s => s.StudentProfile)
                .ThenInclude(sp => sp.UserDevice)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subscription == null)
                return OperationResult.Failure(Global.SubscriptionNotFound);

            // Can only be activated if the status is "Expired" or "Cancelled"
            if (subscription.SubscriptionStatus != SubscriptionStatus.Expired 
                && subscription.SubscriptionStatus != SubscriptionStatus.Cancelled)
                return OperationResult.Failure(Global.SubscriptionActivateInvalidStatus);

            subscription.SubscriptionStatus = SubscriptionStatus.Active;

            // If the expiration date does not exist or has already expired, we extend it.
            if (!subscription.ExpiryDate.HasValue || subscription.ExpiryDate <= DateTime.UtcNow)
            {
                subscription.ExpiryDate = DateTime.UtcNow.AddMonths(subscription.Course.DurationInMonths);
            }

            _dbContext.Subscriptions.Update(subscription);
            await _dbContext.SaveChangesAsync();

            await _notificationService
                .SubscribeStudentToCourseTopicAsync(
                subscription.StudentProfile.UserDevice?.FCMToken,
                subscription.Course.Id);

            await _notificationService
                .SendFcmToStudentAsync(subscription.StudentProfile.Id,
                Global.Notif_SubscriptionActivated,
                string.Format(Global.Notif_SubscriptionToCourseActivated, subscription.Course.Name),
                NotificationType.SubscriptionActivated,
                dataId: subscription.Course.Id);

            return OperationResult.Succeeded(Global.SubscriptionActivateSuccess);
        }

        public async Task<OperationResult> CancelSubscription(int id)
        {
            var subscription = await _dbContext.Subscriptions
                .Include(s => s.Course)
                .Include(s => s.StudentProfile)
                .ThenInclude(sp => sp.UserDevice)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subscription == null)
                return OperationResult.Failure(Global.SubscriptionNotFound);

            // You can only unsubscribe if it is "Active"
            if (subscription.SubscriptionStatus != SubscriptionStatus.Active)
                return OperationResult.Failure(Global.SubscriptionCancelInvalidStatus);

            subscription.SubscriptionStatus = SubscriptionStatus.Cancelled;

            _dbContext.Subscriptions.Update(subscription);
            await _dbContext.SaveChangesAsync();

            await _notificationService
                .UnsubscribeStudentFromCourseTopicAsync(
                subscription.StudentProfile.UserDevice?.FCMToken,
                subscription.Course.Id);

            await _notificationService
                .SendFcmToStudentAsync(
                subscription.StudentProfile.Id,
                Global.Notif_SubscriptionCancelled,
                string.Format(Global.Notif_SubscriptionToCourseCancelled, subscription.Course.Name),
                NotificationType.SubscriptionCancelled);

            return OperationResult.Succeeded(Global.SubscriptionCancelSuccess);
        }

        public async Task ExpireEndedSubscriptionsAsync()
        {
            var now = DateTime.UtcNow;

            var expiredSubscriptions = await _dbContext.Subscriptions
                .Where(s =>
                    (s.SubscriptionStatus == SubscriptionStatus.Active || s.SubscriptionStatus == SubscriptionStatus.Cancelled) &&
                    s.ExpiryDate.HasValue &&
                    s.ExpiryDate < now)
                .ToListAsync();

            foreach (var subscription in expiredSubscriptions)
            {
                subscription.SubscriptionStatus = SubscriptionStatus.Expired;
            }

            if (expiredSubscriptions.Count > 0)
            {
                _dbContext.Subscriptions.UpdateRange(expiredSubscriptions);
                await _dbContext.SaveChangesAsync();
            }
        }

        private Payment? GetMainPayment(Subscription sub)
        {
            return sub.Payments
                .OrderByDescending(p => p.PaymentDate ?? p.DateCreated)
                .FirstOrDefault();
        }
    }
}
