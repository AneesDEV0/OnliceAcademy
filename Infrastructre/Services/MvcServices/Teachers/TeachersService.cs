using AutoMapper;
using Data.Constants;
using Data.DbContext;
using Data.Models;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.OtpCode;
using Infrastructre.Dtos.TeacherAccount;
using Infrastructre.Helpers;
using Infrastructre.Services.FileService;
using Infrastructre.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Linq.Dynamic.Core;

namespace Infrastructre.Services.MvcServices.Teachers
{
    public class TeachersService : ITeachersService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public TeachersService(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext dbContext,
            IFileService fileService,
            IMapper mapper)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<Result<RegisterTeacherResponseDto>> RegisterTeacherAsync(RegisterTeacherDto dto)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var normalizedPhone = PhoneNumberHelper.NormalizePhoneNumber(dto.PhoneNumber);
                if (normalizedPhone is null)
                    return Result<RegisterTeacherResponseDto>.Fail(
                        MvcResources.Global.InvalidPhoneNumberFormat, (int)HttpStatusCode.BadRequest);

                var user = await _userManager.Users
                    .IgnoreQueryFilters()
                    .Include(u => u.TeacherProfile)
                    .FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone);

                TeacherProfileDto teacherProfileDto;

                if (user is not null)
                    teacherProfileDto = await HandleExistingUserAsync(user, dto);
                else
                    teacherProfileDto = await CreateNewUserAsync(dto, normalizedPhone);

                await HandleFilesAsync(dto, user);

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return Result<RegisterTeacherResponseDto>.Success(
                    new RegisterTeacherResponseDto(
                        teacherProfileDto,
                        new SMSSendResultMessageDto
                        {
                            ResultMessage = MvcResources.Global.OperationSuccess,
                            WhatsAppSupportMessage = ""
                        }));
            }
            catch
            {
                await transaction.RollbackAsync();
                return Result<RegisterTeacherResponseDto>.Fail(
                    MvcResources.Global.InternalServerError, (int)HttpStatusCode.InternalServerError);
            }
        }

        public async Task<PagedResultDto<List<TeacherProfileDto>>> GetAllTeachersAsync
            (PagedResultRequestDto<TeacherProfileDto> input)
        {
            // Base query with necessary joins
            var query = _dbContext.TeacherProfiles
                .Include(tp => tp.ApplicationUser)
                .Include(tp => tp.City)
                .AsQueryable();

            // Apply filters
            query = ApplyTeacherFilters(query, input.SearchValue);

            // Apply sorting
            query = ApplySorting(query, input.SortColumn, input.SortColumnDirection);

            // Total count before paging
            var totalCount = await query.CountAsync();

            // Apply paging
            var teachers = await query
                .Skip(input.Skip)
                .Take(input.PageSize)
                .ToListAsync();

            var teacherDtos = _mapper.Map<List<TeacherProfileDto>>(teachers);

            return new PagedResultDto<List<TeacherProfileDto>>
            {
                Data = teacherDtos,
                TotalCount = totalCount
            };
        }

        public async Task<TeacherProfileDto?> GetTeacherDetailsAsync(int id)
        {
            var teacher = await _dbContext.TeacherProfiles
                .Include(tp => tp.ApplicationUser)
                .Include(tp => tp.City)
                .Include(tp => tp.Courses)
                .AsSplitQuery()
                .FirstOrDefaultAsync(tp => tp.Id == id);

            if (teacher == null)
                return null;

            var dto = _mapper.Map<TeacherProfileDto>(teacher);

            return dto;
        }

        public async Task<Result<TeacherProfileDto>> UpdateTeacherProfileAsync
            (int teacherId, UpdateTeacherProfileDto updateDto)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                // جلب المستخدم والمدرس مع التحقق من عدم الحذف
                var user = await _userManager.Users
                    .Include(u => u.TeacherProfile)
                    .FirstOrDefaultAsync(u => u.TeacherProfile.Id == teacherId && !u.IsDeleted);

                if (user == null)
                    return Result<TeacherProfileDto>.Fail(MvcResources.Global.NotFound);

                var teacherProfile = user.TeacherProfile;
                if (teacherProfile == null)
                    return Result<TeacherProfileDto>.Fail(MvcResources.Global.NotFound);

                // تحديث بيانات المستخدم الأساسية
                if (!string.IsNullOrWhiteSpace(updateDto.FullName))
                    user.FullName = updateDto.FullName;

                if (updateDto.Gender != null)
                    user.Gender = updateDto.Gender;

                // تحديث بيانات TeacherProfile باستخدام IMapper
                _mapper.Map(updateDto, teacherProfile);

                // معالجة الملفات: الصورة الشخصية والسيرة الذاتية
                if (updateDto.Photo != null)
                {
                    var photoPath = await _fileService.SaveFileAsync
                        (updateDto.Photo, MvcResources.Global.TeacherPhoto, user.Id.ToString());
                    if (!string.IsNullOrEmpty(teacherProfile.PhotoPath))
                        _fileService.DeleteFile(teacherProfile.PhotoPath);
                    teacherProfile.PhotoPath = photoPath;
                }

                if (updateDto.ResumeFile != null)
                {
                    var resumePath = await _fileService.SaveFileAsync
                        (updateDto.ResumeFile, MvcResources.Global.TeacherResumes, user.Id.ToString());
                    if (!string.IsNullOrEmpty(teacherProfile.ResumeFilePath))
                        _fileService.DeleteFile(teacherProfile.ResumeFilePath);
                    teacherProfile.ResumeFilePath = resumePath;
                }

                // حفظ التغييرات
                await _userManager.UpdateAsync(user);
                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                // تجهيز DTO للإرجاع
                var dto = _mapper.Map<TeacherProfileDto>(teacherProfile);
                dto.FullName = user.FullName;
                dto.Gender = user.Gender;

                return Result<TeacherProfileDto>.Success(dto);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Result<TeacherProfileDto>.Fail
                    (MvcResources.Global.InternalServerError, (int)HttpStatusCode.InternalServerError);
            }
        }

        public async Task<OperationResult> DeleteTeacherAsync(int id)
        {
            var result = new OperationResult();

            try
            {
                var teacher = await _dbContext.TeacherProfiles
                    .Include(tp => tp.ApplicationUser)
                    .Include(tp => tp.Courses)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(tp => tp.Id == id);

                if (teacher == null)
                {
                    result.Message = MvcResources.Global.NotFound;
                    return result;
                }

                var user = teacher.ApplicationUser;

                // Soft delete the user
                user.IsDeleted = true;
                user.IsActive = false;
                user.PhoneNumberConfirmed = false;
                user.DateDeleted = DateTime.UtcNow;

                // Soft delete the teacher profile
                teacher.IsDeleted = true;
                teacher.DateDeleted = DateTime.UtcNow;

                // Remove associated files (Photo & Resume)
                if (!string.IsNullOrEmpty(teacher.PhotoPath))
                {
                    _fileService.DeleteFile(teacher.PhotoPath);
                    teacher.PhotoPath = null;
                }

                if (!string.IsNullOrEmpty(teacher.ResumeFilePath))
                {
                    _fileService.DeleteFile(teacher.ResumeFilePath);
                    teacher.ResumeFilePath = null;
                }

                // Optionally, remove linked courses or notifications if needed
                if (teacher.Courses != null && teacher.Courses.Any())
                {
                    foreach (var course in teacher.Courses)
                    {
                        course.IsDeleted = true;
                        course.DateDeleted = DateTime.UtcNow;
                    }
                }

                await _userManager.UpdateSecurityStampAsync(user);
                await _userManager.UpdateAsync(user);
                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = MvcResources.Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = MvcResources.Global.Failed;
            }

            return result;
        }


        public async Task<OperationResult> ToggleTeacherActivationAsync(int id)
        {
            var teacherProfile = await _dbContext.TeacherProfiles
                .Include(tp => tp.ApplicationUser)
                .FirstOrDefaultAsync(tp => tp.Id == id);

            if (teacherProfile?.ApplicationUser == null)
                return OperationResult.NotFound(MvcResources.Global.NotFound);

            teacherProfile.ApplicationUser.IsActive = !teacherProfile.ApplicationUser.IsActive;

            await _dbContext.SaveChangesAsync();

            var message = teacherProfile.ApplicationUser.IsActive
                ? MvcResources.Global.ActivatedSuccessfully
                : MvcResources.Global.DeactivatedSuccessfully;

            return OperationResult.Succeeded(message);
        }


        #region Private Helper Methods

        private async Task<TeacherProfileDto> HandleExistingUserAsync(ApplicationUser user, RegisterTeacherDto dto)
        {
            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Count != 1 || roles[0] != RoleNames.Teacher)
                throw new InvalidOperationException(MvcResources.Global.WrongAccountTypeLogin);

            await ValidatePasswordAsync(user, dto.Password);

            if (user.IsDeleted)
            {
                ReactivateDeletedUser(user, dto);
            }
            else
            {
                throw new InvalidOperationException(MvcResources.Global.PhoneNumberAlreadyExists);
            }

            return _mapper.Map<TeacherProfileDto>(user.TeacherProfile);
        }

        private async Task<TeacherProfileDto> CreateNewUserAsync(RegisterTeacherDto dto, string normalizedPhone)
        {
            var user = new ApplicationUser
            {
                PhoneNumber = normalizedPhone,
                UserName = normalizedPhone,
                FullName = dto.FullName,
                Gender = dto.Gender,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumberConfirmed = false
            };

            await ValidatePasswordAsync(user, dto.Password);

            var createUserResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createUserResult.Succeeded)
                throw new InvalidOperationException(createUserResult.Errors.First().Description);

            await _userManager.AddToRoleAsync(user, RoleNames.Teacher);

            var teacherProfile = new TeacherProfile
            {
                ApplicationUserId = user.Id,
                Bio = dto.Bio,
                Qualification = dto.Qualification,
                Specialization = dto.Specialization,
                ExperienceYears = dto.ExperienceYears,
                SchoolName = dto.SchoolName,
                WhatsAppLink = dto.WhatsAppLink,
                CityId = dto.CityId
            };

            await _dbContext.TeacherProfiles.AddAsync(teacherProfile);
            await _dbContext.SaveChangesAsync();

            user.TeacherProfile = teacherProfile;

            return _mapper.Map<TeacherProfileDto>(teacherProfile);
        }

        private async Task ValidatePasswordAsync(ApplicationUser user, string password)
        {
            foreach (var validator in _userManager.PasswordValidators)
            {
                var result = await validator.ValidateAsync(_userManager, user, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        private void ReactivateDeletedUser(ApplicationUser user, RegisterTeacherDto dto)
        {
            user.IsActive = true;
            user.IsDeleted = false;
            user.DateDeleted = null;
            user.PhoneNumberConfirmed = false;
            user.FullName = dto.FullName;
            user.Gender = dto.Gender;

            user.TeacherProfile.IsDeleted = false;
            user.TeacherProfile.DateDeleted = null;
            user.TeacherProfile.Bio = dto.Bio;
            user.TeacherProfile.Qualification = dto.Qualification;
            user.TeacherProfile.Specialization = dto.Specialization;
            user.TeacherProfile.ExperienceYears = dto.ExperienceYears;
            user.TeacherProfile.SchoolName = dto.SchoolName;
            user.TeacherProfile.WhatsAppLink = dto.WhatsAppLink;
            user.TeacherProfile.CityId = dto.CityId;
        }

        private async Task HandleFilesAsync(RegisterTeacherDto dto, ApplicationUser user)
        {
            if (dto.Photo != null)
            {
                var photoPath = await _fileService.SaveFileAsync(dto.Photo, MvcResources.Global.TeacherPhoto, user.Id.ToString());
                user.TeacherProfile.PhotoPath = photoPath;
            }

            if (dto.ResumeFile != null)
            {
                var resumePath = await _fileService.SaveFileAsync(dto.ResumeFile, MvcResources.Global.TeacherResumes, user.Id.ToString());
                user.TeacherProfile.ResumeFilePath = resumePath;
            }
        }


        // Helper method to apply filters
        private IQueryable<TeacherProfile> ApplyTeacherFilters(
            IQueryable<TeacherProfile> query,
            TeacherProfileDto searchValue)
        {
            if (!string.IsNullOrWhiteSpace(searchValue.Keyword))
            {
                query = query.Where(tp =>
                    tp.ApplicationUser.FullName.Contains(searchValue.Keyword) ||
                    tp.ApplicationUser.PhoneNumber.Contains(searchValue.Keyword));
            }

            if (searchValue.IsActive.HasValue)
                query = query.Where(tp => tp.ApplicationUser.IsActive == searchValue.IsActive.Value);

            if (searchValue.Gender.HasValue)
                query = query.Where(tp => tp.ApplicationUser.Gender == searchValue.Gender.Value);

            if (searchValue.CityId.HasValue && searchValue.CityId.Value > 0)
                query = query.Where(tp => tp.CityId == searchValue.CityId.Value);

            return query;
        }

        // Helper method to apply sorting
        private IQueryable<TeacherProfile> ApplySorting(
            IQueryable<TeacherProfile> query,
            string sortColumn,
            string sortDirection)
        {
            if (!string.IsNullOrWhiteSpace(sortColumn))
            {
                var direction = string.IsNullOrWhiteSpace(sortDirection) ? "asc" : sortDirection;
                query = query.OrderBy($"{sortColumn} {direction}");
            }
            else
            {
                query = query.OrderBy(tp => tp.ApplicationUser.FullName);
            }

            return query;
        }

        #endregion
    }
}