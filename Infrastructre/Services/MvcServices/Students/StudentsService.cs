using AutoMapper;
using Data.DbContext;
using Data.Enums;
using Data.Models;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.City;
using Infrastructre.Dtos.Country;
using Infrastructre.Dtos.Location;
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Dtos.Course;
using Infrastructre.Extensions;
using Infrastructre.MvcResources;
using Infrastructre.Services.FileService;
using Infrastructre.Services.NotificationService;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using static Data.Constants.PermissionNames;

namespace Infrastructre.Services.MvcServices.Students
{
    public class StudentsService : IStudentsService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;
        private readonly INotificationService _notificationService;

        public StudentsService
            (ApplicationDbContext context,
            IMapper mapper,
            UserManager<ApplicationUser> userManager,
            IFileService fileService,
            INotificationService notificationService)

        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _fileService = fileService;
            _notificationService = notificationService;
        }

        public async Task<PagedResultDto<List<StudentProfileDto>>> GetAllStudentsAsync(PagedResultRequestDto<StudentProfileDto> input)
        {
            var students = _context.StudentProfiles
                .Include(sp => sp.ApplicationUser)
                .Include(sp => sp.City)
                    .ThenInclude(c => c.Country)
                .AsQueryable();

            students = students
                .WhereIf(!string.IsNullOrWhiteSpace(input.SearchValue.Keyword),
                         sp => sp.ApplicationUser.FullName.Contains(input.SearchValue.Keyword) ||
                               sp.ApplicationUser.PhoneNumber.Contains(input.SearchValue.Keyword))
            
            .WhereIf(input.SearchValue.IsActive == true || input.SearchValue.IsActive == false,
                         sp => sp.ApplicationUser.IsActive == input.SearchValue.IsActive)
            .WhereIf(input.SearchValue.Gender >= 0,
                     sp => sp.ApplicationUser.Gender == input.SearchValue.Gender)
            .WhereIf(input.SearchValue.CityId > 0,
                     sp => sp.CityId == input.SearchValue.CityId)
            .WhereIf(input.SearchValue.CountryId > 0,
                     sp => sp.City != null && sp.City.CountryId == input.SearchValue.CountryId)
            .WhereIf(input.SearchValue.PhoneNumberConfirmed == true || input.SearchValue.PhoneNumberConfirmed == false,
                        sp => sp.ApplicationUser.PhoneNumberConfirmed == input.SearchValue.PhoneNumberConfirmed);
            
            if (!string.IsNullOrEmpty(input.SortColumn) && !string.IsNullOrEmpty(input.SortColumnDirection))
            {
                var sortDirection = string.IsNullOrWhiteSpace(input.SortColumnDirection) ? "asc" : input.SortColumnDirection;
                students = students.OrderBy($"{input.SortColumn} {sortDirection}");
            }

            var studentList = await students
                .Skip(input.Skip)
                .Take(input.PageSize)
                .ToListAsync();

            return new PagedResultDto<List<StudentProfileDto>>
            {
                Data = _mapper.Map<List<StudentProfileDto>>(studentList),
                TotalCount = await students.CountAsync()
            };
        }

        public async Task<List<CountryDto>> GetCountriesAsync()
        {
            var countries = await _context.Countries
                .OrderBy(c => c.Name)
                .ToListAsync();

            return _mapper.Map<List<CountryDto>>(countries);
        }

        public async Task<List<CityDto>> GetCitiesAsync()
        {
            var cities = await _context.Cities
                .OrderBy(c => c.Name)
                .ToListAsync();

            return _mapper.Map<List<CityDto>>(cities);
        }

        public async Task<StudentProfileDto?> GetStudentDetailsAsync(int id)
        {
            var student = await _context.StudentProfiles
                .Include(sp => sp.ApplicationUser)
                .Include(sp => sp.UserDevice)
                .Include(sp => sp.City)
                    .ThenInclude(c => c.Country)
                .AsSplitQuery()
                .FirstOrDefaultAsync(sp => sp.Id == id);

            if (student == null)
                return null;

            var dto = _mapper.Map<StudentProfileDto>(student);

            var studentLocations = await _context.Locations
                .Where(l => l.StudentProfileId == student.Id)
                .ToListAsync();

            dto.Locations = _mapper.Map<List<LocationDto>>(studentLocations);

            return dto;
        }

        public async Task<OperationResult> ToggleActivationAsync(int id)
        {
            var studentProfile = await _context.StudentProfiles
                .Include(sp => sp.ApplicationUser)
                .FirstOrDefaultAsync(sp => sp.Id == id);

            if (studentProfile?.ApplicationUser == null)
                return OperationResult.NotFound(Global.StudentNotFound);

            studentProfile.ApplicationUser.IsActive = !studentProfile.ApplicationUser.IsActive;
            await _context.SaveChangesAsync();

            return OperationResult.Succeeded(studentProfile.ApplicationUser.IsActive
                          ? Global.ActivatedSuccessfully : Global.DeactivatedSuccessfully);
        }

        public async Task<OperationResult> TogglePhoneConfirmationAsync(int id)
        {
            var studentProfile = await _context.StudentProfiles
                .Include(sp => sp.ApplicationUser)
                .FirstOrDefaultAsync(sp => sp.Id == id);

            if (studentProfile?.ApplicationUser == null)
                return OperationResult.NotFound(Global.StudentNotFound);

            studentProfile.ApplicationUser.PhoneNumberConfirmed = !studentProfile.ApplicationUser.PhoneNumberConfirmed;
            await _context.SaveChangesAsync();

            return OperationResult.Succeeded(studentProfile.ApplicationUser.PhoneNumberConfirmed
                          ? Global.PhoneConfirmedSuccessfully : Global.PhoneUnconfirmedSuccessfully);
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var result = new OperationResult();

            try
            {
                var student = await _context.StudentProfiles
                    .Include(sp => sp.ApplicationUser)
                    .Include(sp => sp.UserDevice)
                    .Include(sp => sp.Locations)
                    .Include(sp => sp.Subscriptions)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(sp => sp.Id == id);

                if (student == null)
                {
                    result.Message = Global.StudentNotFound;
                    return result;
                }

                var user = student.ApplicationUser;

                // Soft delete the user
                user.IsDeleted = true;
                user.IsActive = false;
                user.PhoneNumberConfirmed = false;
                user.DateDeleted = DateTime.UtcNow;

                // Soft delete the student profile
                student.IsDeleted = true;
                student.DateDeleted = DateTime.UtcNow;

                // Remove linked user device if exists
                if (student.UserDevice != null)
                    _context.UserDevices.Remove(student.UserDevice);

                // Remove linked locations if any
                if (student.Locations != null && student.Locations.Any())
                    _context.Locations.RemoveRange(student.Locations);

                // Soft delete student subscriptions
                foreach (var sub in student.Subscriptions ?? Enumerable.Empty<Subscription>())
                {
                    sub.IsDeleted = true;
                    sub.DateDeleted = DateTime.UtcNow;

                    sub.ExpiryDate = DateTime.UtcNow;
                    sub.SubscriptionStatus = SubscriptionStatus.Expired;
                }

                if (student.ApplicationUser.ProfilePhotoPath != null)
                {
                    _fileService.DeleteFile(student.ApplicationUser.ProfilePhotoPath);

                    student.ApplicationUser.ProfilePhotoPath = null;
                }

                await _userManager.UpdateSecurityStampAsync(user);
                await _userManager.UpdateAsync(user);
                await _context.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<List<CourseNameDto>> GetAvailableCoursesForStudentAsync(int studentId)
        {
            var courses = await _context.Courses
                    .Include(s => s.Category)
                    .Where(course =>
                        !_context.Subscriptions.Any(sub =>
                            sub.StudentProfileId == studentId &&
                            sub.CourseId == course.Id &&
                            sub.SubscriptionStatus == SubscriptionStatus.Active)
                    )
                    .OrderBy(s => s.Category.Order)
                    .ToListAsync();

            return _mapper.Map<List<CourseNameDto>>(courses);
        }

        public async Task<OperationResult> AssignSubscriptionAsync(int studentId, int courseId)
         {
            var student = await _context.StudentProfiles
                .Include(sp => sp.ApplicationUser)
                .Include(sp => sp.UserDevice)
                .FirstOrDefaultAsync(sp => sp.Id == studentId);

            if (student == null)
                return OperationResult.Failure(Global.StudentNotFound);

            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                return OperationResult.Failure(Global.CourseNotFound);
            }

            var existingSubscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.StudentProfileId == studentId && s.CourseId == courseId);

            if (existingSubscription != null)
            {
                if (existingSubscription.SubscriptionStatus == SubscriptionStatus.Active)
                {
                    return OperationResult.Failure(Global.AlreadySubscribed);
                }

                // Update of the previously effective subscription
                existingSubscription.SubscriptionStatus = SubscriptionStatus.Active;
                existingSubscription.ActivateSubscriptionDate = DateTime.UtcNow;
                existingSubscription.ExpiryDate = DateTime.UtcNow.AddMonths(course.DurationInMonths);

                _context.Subscriptions.Update(existingSubscription);
            }
            else
            {
                // Create a new subscription
                var newSubscription = new Subscription
                {
                    StudentProfileId = studentId,
                    CourseId = courseId,
                    SubscriptionStatus = SubscriptionStatus.Active,
                    ActivateSubscriptionDate = DateTime.UtcNow,
                    ExpiryDate = DateTime.UtcNow.AddMonths(course.DurationInMonths)
                };

                await _context.Subscriptions.AddAsync(newSubscription);
            }

            await _context.SaveChangesAsync();

            await _notificationService.SubscribeStudentToCourseTopicAsync(
                student.UserDevice?.FCMToken,
                course.Id);

            await _notificationService.SendFcmToStudentAsync(
                student.Id,
                Global.Notif_NewSubscription,
                string.Format(Global.Notif_SubscriptionToCourseActivated, course.Name),
                NotificationType.SubscriptionActivated,
                dataId: course.Id);

            return OperationResult.Succeeded(Global.SubscriptionAssignedSuccessfully);
        }

    }
}
