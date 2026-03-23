using AutoMapper;
using Data.DbContext;
using Data.Enums;
using Infrastructre.Dtos.Course;
using Infrastructre.Projections;
using Infrastructre.Services.ApiServices.StudentProfileService;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Infrastructre.Services.ApiServices.CourseService
{
    public class CourseService : ICourseService
    {

        private readonly IStudentProfileService _studentProfileService;
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public CourseService(
            IStudentProfileService studentProfileService,
            ApplicationDbContext dbContext,
            IMapper mapper)
        {
            _studentProfileService = studentProfileService;
            _dbContext = dbContext;
            _mapper = mapper;
        }
        
        public async Task<Result<CourseDto>> PublicGetByIdAsync(int id)
        {
            var course = await _dbContext.Courses
                .AsNoTracking()
                .AsSplitQuery()
                .Where(s => s.Id == id)
                .Select(CourseProjections.FullCourseProjection(false))
                .FirstOrDefaultAsync();

            if (course == null)
                return Result<CourseDto>.Fail(ApiResources.NotFound, (int)HttpStatusCode.NotFound);

            // تعيين قيمة IsPaymentEnabled بعد الحصول على course
            course.IsPaymentEnabled = await _dbContext.BankAccountInfo
                .Select(b => b.IsPaymentEnabled)
                .FirstOrDefaultAsync();

            return Result<CourseDto>.Success(course);
        }

        public async Task<Result<CourseDto>> GetByIdWithSubscriptionCheckAsync(int courseId, string userId)
        {
            int? studentProfileId = await _studentProfileService.GetStudentProfileIdAsync(int.Parse(userId));

            if (studentProfileId == null)
                return Result<CourseDto>.Fail(ApiResources.UserNotFound,
                  (int)HttpStatusCode.NotFound);

            var subscription = await _dbContext.Subscriptions
                .AsNoTracking()
                .Where(s => s.StudentProfileId == studentProfileId
                         && s.CourseId == courseId
                         && (!s.ExpiryDate.HasValue || s.ExpiryDate > DateTime.UtcNow))
                .FirstOrDefaultAsync();

            var subscriptionStatus = subscription?.SubscriptionStatus;
            bool hasActiveSubscription = subscriptionStatus == SubscriptionStatus.Active;

            var course = await _dbContext.Courses
                .AsNoTracking()
                .AsSplitQuery()
                .Where(s => s.Id == courseId)
                .Select(CourseProjections
                .FullCourseProjection(hasActiveSubscription, subscriptionStatus, studentProfileId))
                .FirstOrDefaultAsync();

            if (course == null)
                return Result<CourseDto>.Fail(ApiResources.NotFound, (int)HttpStatusCode.NotFound);

            if (course == null)
                return Result<CourseDto>.Fail(ApiResources.NotFound, (int)HttpStatusCode.NotFound);
            
            // Get Enable Payment
            var isPaymentEnabled = await _dbContext.BankAccountInfo
                .Select(b => b.IsPaymentEnabled)
                .FirstOrDefaultAsync();

            course.IsPaymentEnabled = isPaymentEnabled;

            return Result<CourseDto>.Success(course);
        }
    }
}
