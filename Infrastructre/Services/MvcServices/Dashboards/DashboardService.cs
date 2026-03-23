using AutoMapper;
using Data.DbContext;
using Data.Enums;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.Dashboards;
using Infrastructre.Dtos.Course;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructre.Services.MvcServices.Dashboards
{
	public class DashboardService : IDashboardService
	{
		private readonly ApplicationDbContext _db;
		private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardService(
			IMapper mapper, 
			ApplicationDbContext db,
			IHttpContextAccessor httpContextAccessor,
			UserManager<ApplicationUser> userManager)
		{
			_db = db;
			_mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
			_userManager = userManager;
        }

        public async Task<DashboardDto> GetData()
		{
            var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? string.Empty;

            var fullName = await _userManager.Users
                .Where(u => u.UserName == userName)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync() ?? userName;

            var subscriptions = await _db.Subscriptions.ToListAsync();
            var activeCount = subscriptions.Count(s => s.SubscriptionStatus == SubscriptionStatus.Active);
            var pendingCount = subscriptions.Count(s => s.SubscriptionStatus == SubscriptionStatus.PendingPayment);

            return new DashboardDto()
			{
				UserFullName = fullName,
				NumberOfStudents = await _db.StudentProfiles.CountAsync(s => s.ApplicationUser.IsActive),
				NumberOfCourses = await _db.Courses.CountAsync(),
				NumberOfSubscription = activeCount,
                NumberOfCategories = await _db.Categories.CountAsync(),
				NumberOfPendingSubscriptions = pendingCount,
				LatestCourses = await GetLatestCoursesAsync()
			};
		}

		private async Task<List<CourseDto>> GetLatestCoursesAsync()
		{
			var courses = await _db.Courses
				.Include(s => s.Category)
			    .OrderByDescending(x => x.DateCreated)
			    .Take(5)
			    .ToListAsync();

            return _mapper.Map<List<CourseDto>>(courses);
        }
	}
}
