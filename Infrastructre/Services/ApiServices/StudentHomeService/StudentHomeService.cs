using AutoMapper;
using Data.DbContext;
using Data.Models;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.Banners;
using Infrastructre.Dtos.Categories;
using Infrastructre.Dtos.StudentHome;
using Infrastructre.Dtos.Course;
using Infrastructre.Extensions;
using Infrastructre.Projections;
using Infrastructre.Services.ApiServices.StudentProfileService;
using Infrastructre.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using static Data.Constants.PermissionNames;

namespace Infrastructre.Services.ApiServices.StudentHomeService
{
    public class StudentHomeService : IStudentHomeService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IStudentProfileService _studentProfileService;

        public StudentHomeService(UserManager<ApplicationUser> userManager,
            ApplicationDbContext dbContext,
            IMapper mapper,
            IStudentProfileService studentProfileService)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _mapper = mapper;
            _studentProfileService = studentProfileService;
        }

        public async Task<Result<StudentHomeDataDto>> GetHomeDataAsync(string? userId)
        {
            StudentHomeProfileDto? studentHomeProfile = null;

            int? studentProfileId = null;

            if (!string.IsNullOrWhiteSpace(userId))
            {
                var user = await _dbContext.Users
                    .AsNoTracking()
                    .Where(u => u.Id.ToString() == userId && u.IsActive && !u.IsDeleted)
                    .Select(user => new
                    {
                        StudentProfileId = user.StudentProfile.Id,
                        user.PhoneNumber,
                        user.FullName,
                        user.ProfilePhotoPath,
                    })
                    .FirstOrDefaultAsync();

                if (user != null)
                {
                    studentProfileId = user.StudentProfileId;

                    studentHomeProfile = new StudentHomeProfileDto
                    {
                        PhoneNumber = user.PhoneNumber ?? "-",
                        FullName = user.FullName,
                        ProfilePhotoPath = user.ProfilePhotoPath,
                    };
                }
            }

            var banners = await _dbContext.Banners
                .AsNoTracking()
                .Where(b => b.IsActive)
                .Select(b => _mapper.Map<BannerDto>(b))
                .ToListAsync();

            var categories = await _dbContext.Categories
                .AsNoTracking()
                .Include(st => st.Courses)
                .Where(st => st.IsActive)
                .OrderBy(st => st.Order)
                .Select(st => new CategoryDto
                {
                    Id = st.Id,
                    Name = st.Name,
                    Order = st.Order,
                    IsActive = st.IsActive,
                    Courses = st.Courses
                        .AsQueryable()
                        .Select(CourseProjections.LightCourseProjection(studentProfileId))
                        .ToList()
                })
                .ToListAsync();

            var homeData = new StudentHomeDataDto
            {
                StudentData = studentHomeProfile,
                Banners = banners,
                Stages = categories,
            };

            return Result<StudentHomeDataDto>.Success(homeData);
        }

        //public async Task<Result<List<LightCourseDto>>> PublicFilterSearchCoursesAsync(string? userId, FilterSearchCoursesRequestDto requestDto)
        //{
        //    int? studentProfileId = null;

        //    if (int.TryParse(userId, out int parsedUserId))
        //    {
        //        studentProfileId = await _studentProfileService.GetStudentProfileIdAsync(parsedUserId);
        //    }

        //    List<LightCourseDto> courses = await _dbContext.Courses
        //        .AsNoTracking()
        //        .Where(s => s.Stage.IsActive)
        //        .WhereIf(!string.IsNullOrWhiteSpace(requestDto.SearchKeyword),
        //            s => EF.Functions.Like(s.Name, $"%{requestDto.SearchKeyword}%")
        //        || EF.Functions.Like(s.TeacherName, $"%{requestDto.SearchKeyword}%"))
        //        .WhereIf(requestDto.StageId.HasValue,
        //            s => s.StageId == requestDto.StageId)
        //        .WhereIf(requestDto.Semester.HasValue,
        //            s => s.Semester == requestDto.Semester)
        //        .Skip(requestDto.SkipCount ?? 0)
        //        .Take(requestDto.LimitCount ?? int.MaxValue)
        //        .Select(CourseProjections.LightCourseProjection(studentProfileId))
        //        .ToListAsync();

        //    // Get Enable Payment
        //    var isPaymentEnabled = await _dbContext.BankAccountInfo
        //        .Select(b => b.IsPaymentEnabled)
        //        .FirstOrDefaultAsync();


        //    return Result<List<LightCourseDto>>.Success(courses);
        //}

        public async Task<Result<object>> PublicFilterSearchCoursesAsync(string? userId, FilterSearchCoursesRequestDto requestDto)
        {
            int? studentProfileId = null;

            if (int.TryParse(userId, out int parsedUserId))
            {
                studentProfileId = await _studentProfileService.GetStudentProfileIdAsync(parsedUserId);
            }

            var courses = await _dbContext.Courses
                .AsNoTracking()
                .Where(s => s.Category.IsActive)
                .WhereIf(!string.IsNullOrWhiteSpace(requestDto.SearchKeyword),
                    s => EF.Functions.Like(s.Name, $"%{requestDto.SearchKeyword}%") ||
                         EF.Functions.Like(s.TeacherProfile.ApplicationUser.FullName, $"%{requestDto.SearchKeyword}%"))
                .WhereIf(requestDto.CategoryId.HasValue, s => s.CategoryId == requestDto.CategoryId)
                .Skip(requestDto.SkipCount ?? 0)
                .Take(requestDto.LimitCount ?? int.MaxValue)
                .Select(CourseProjections.LightCourseProjection(studentProfileId))
                .ToListAsync();

            var isPaymentEnabled = await _dbContext.BankAccountInfo
                .Select(b => b.IsPaymentEnabled)
                .FirstOrDefaultAsync();

            var result = new
            {
                items = courses,
                isPaymentEnabled
            };

            return Result<object>.Success(result);
        }

    }
}
