using AutoMapper;
using Data.Constants;
using Data.DbContext;
using Data.Enums;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.ApplicationRole;
using Infrastructre.Dtos.ApplicationUser;
using Infrastructre.Extensions;
using Infrastructre.MvcResources;
using Infrastructre.Services.FileService;
using Infrastructre.Services.PermissionService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Security.Claims;

namespace Infrastructre.Services.MvcServices.ApplicationUsers
{
    public class ApplicationUsersService : IApplicationUsersService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IFileService _fileService;
        private readonly IPermissionService _permissionService;

        private const string ExcludedStudentRoleName = RoleNames.Student;
        private const string ExcludedTeacherRoleName = RoleNames.Teacher;

        public ApplicationUsersService
            (ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IFileService fileService,
            IPermissionService permissionService)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _fileService = fileService;
            _permissionService = permissionService;
        }

        public async Task<PagedResultDto<List<ApplicationUserDto>>> GetAllAsync(PagedResultRequestDto<ApplicationUserDto> input)
        {
            // استعلام المستخدمين الأساسي مع استبعاد "Student , Teacher"
            var usersQuery =
                from u in _userManager.Users.AsNoTracking()
                where !u.IsDeleted
                join ur in _context.UserRoles on u.Id equals ur.UserId into urGroup
                from ur in urGroup.DefaultIfEmpty()
                join r in _context.Roles on ur.RoleId equals r.Id into rGroup
                from r in rGroup.DefaultIfEmpty()
                where r == null || r.Name != ExcludedStudentRoleName && r.Name != ExcludedTeacherRoleName
                select u;

            // تطبيق التصفية باستخدام WhereIf
            var keyword = input.SearchValue.Keyword?.Trim();
            usersQuery = usersQuery
                .WhereIf(!string.IsNullOrWhiteSpace(keyword),
                    x => x.FullName.Contains(keyword) || x.UserName.Contains(keyword))
                .WhereIf(input.SearchValue.IsActive != null,
                    x => x.IsActive == input.SearchValue.IsActive)
                .WhereIf(input.SearchValue.Gender >= 0,
                    x => x.Gender == input.SearchValue.Gender);

            // تصفية بالدور إن وُجد
            if (input.SearchValue.RoleId > 0)
            {
                usersQuery = from u in usersQuery
                             join ur in _context.UserRoles on u.Id equals ur.UserId
                             where ur.RoleId == input.SearchValue.RoleId
                             select u;
            }

            // الترتيب الديناميكي
            if (!string.IsNullOrEmpty(input.SortColumn) && !string.IsNullOrEmpty(input.SortColumnDirection))
            {
                usersQuery = usersQuery.OrderBy($"{input.SortColumn} {input.SortColumnDirection}");
            }

            var totalCount = await usersQuery.CountAsync();

            // تقطيع البيانات
            var usersList = await usersQuery
                .Skip(input.Skip)
                .Take(input.PageSize)
                .ToListAsync();

            var userIds = usersList.Select(u => u.Id).ToList();

            // جلب الأدوار للمستخدمين الظاهرين فقط
            var userRolesWithNames = await (
                from ur in _context.UserRoles
                join r in _context.Roles on ur.RoleId equals r.Id
                where userIds.Contains(ur.UserId)
                select new { ur.UserId, RoleId = r.Id, RoleName = r.Name }
            ).ToListAsync();

            var userDtos = _mapper.Map<List<ApplicationUserDto>>(usersList);

            foreach (var userDto in userDtos)
            {
                var userRole = userRolesWithNames.FirstOrDefault(ur => ur.UserId == userDto.Id);
                if (userRole != null)
                {
                    userDto.RoleId = userRole.RoleId;
                    userDto.RoleName = userRole.RoleName;
                }
            }

            return new PagedResultDto<List<ApplicationUserDto>>
            {
                Data = userDtos,
                TotalCount = totalCount
            };
        }

        public async Task<List<ApplicationRoleDto>> GetRolesAsync()
        {
            var roles = await _roleManager.Roles
                .Where(r => r.Name != ExcludedStudentRoleName && r.Name != ExcludedTeacherRoleName)
                .ToListAsync();

            return _mapper.Map<List<ApplicationRoleDto>>(roles);
        }

        public async Task<string?> GetCurrentUserFullNameAsync()
        {
            var userIdString = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdString, out int userId))
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                return user?.FullName;
            }

            return null;
        }

        public async Task<CreateEditApplicationUserDto> GetByIdOrDefaultAsync(int id)
        {
            var user = await _userManager.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

            if (user == null)
                return new CreateEditApplicationUserDto();

            var userDto = _mapper.Map<CreateEditApplicationUserDto>(user);

            // Get role with user
            var roles = await _userManager.GetRolesAsync(user);
            if (roles != null && roles.Count > 0)
            {
                var role = await _roleManager.Roles.FirstOrDefaultAsync(r => r.Name == roles[0]);
                userDto.RoleId = role?.Id;
            }

            return userDto;
        }

        public async Task<OperationResult> CreateAsync(CreateEditApplicationUserDto input)
        {

            try
            {
                var existingUser = await _userManager.FindByNameAsync(input.UserName);
                if (existingUser != null)
                    return OperationResult.Failure(Global.UsernameAlreadyTaken);

                var user = _mapper.Map<ApplicationUser>(input);

                user.DateCreated = DateTime.Now;
                user.IsDeleted = false;
                user.PhoneNumberConfirmed = true;

                var creationResult = await _userManager.CreateAsync(user, input.Password);
                if (!creationResult.Succeeded)
                    return OperationResult.Failure(FormatIdentityErrors(creationResult.Errors));

                // Assign role after creation
                if (input.RoleId != null)
                {
                    var roleResult = await AssignUserRoleAsync(user, input.RoleId.Value);
                    if (!roleResult.Success)
                        return roleResult;
                }

                return OperationResult.Succeeded();
            }
            catch (Exception)
            {
                return OperationResult.Failure(Global.Failed);
            }
        }

        public async Task<OperationResult> UpdateAsync(CreateEditApplicationUserDto input)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(input.Id.ToString());
                if (user == null)
                    return OperationResult.NotFound(Global.UserNotFound);

                if (user.UserName != input.UserName)
                {
                    var existingUser = await _userManager.FindByNameAsync(input.UserName);
                    if (existingUser != null && existingUser.Id != user.Id)
                        return OperationResult.Failure(Global.UsernameAlreadyTaken);
                }

                user.FullName = input.FullName;
                user.UserName = input.UserName;
                user.Gender = input.Gender ?? Gender.Male;
                user.ProfilePhotoPath = input.ProfilePhotoPath;
                user.IsActive = input.IsActive;

                // update role
                if (input.RoleId != null)
                {
                    var roleResult = await AssignUserRoleAsync(user, input.RoleId.Value);
                    if (!roleResult.Success)
                        return roleResult;
                }

                await _permissionService.InvalidateUserPermissionCacheAsync(user.Id);

                if (!string.IsNullOrWhiteSpace(input.Password))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResult = await _userManager.ResetPasswordAsync(user, token, input.Password);
                    if (!passwordResult.Succeeded)
                        return OperationResult.Failure(FormatIdentityErrors(passwordResult.Errors));
                }

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                    return OperationResult.Failure(FormatIdentityErrors(updateResult.Errors));

                return OperationResult.Succeeded();
            }
            catch (Exception)
            {
                return OperationResult.Failure(Global.Failed);
            }
        }

        public async Task<OperationResult> ToggleActivationAsync(int id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id.ToString());
                if (user == null)
                    return OperationResult.NotFound(Global.UserNotFound);

                user.IsActive = !user.IsActive;

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                    return OperationResult.Failure(FormatIdentityErrors(updateResult.Errors));

                var message = user.IsActive ? Global.ActivatedSuccessfully : Global.DeactivatedSuccessfully;
                return OperationResult.Succeeded(message);
            }
            catch (Exception)
            {
                return OperationResult.Failure(Global.Failed);
            }
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id.ToString());
                if (user == null)
                {
                    return OperationResult.NotFound(Global.UserNotFound);
                }

                // Cannot delete the current user
                var currentUserId = int.Parse(_httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                if (user.Id == currentUserId)
                {
                    return OperationResult.Failure(Global.CannotDeleteYourself);
                }

                // Cannot delete the last user
                var totalUsers = _userManager.Users.Count(u => !u.IsDeleted);
                if (totalUsers <= 1)
                {
                    return OperationResult.Failure(Global.CannotDeleteLastUser);
                }

                // Soft-delete the user
                user.UserName = await GenerateUniqueDeletedUsernameAsync(_userManager, user);
                user.IsDeleted = true;
                user.IsActive = false;
                user.PhoneNumberConfirmed = false;
                user.DateDeleted = DateTime.UtcNow;

                if (user.ProfilePhotoPath != null)
                {
                    _fileService.DeleteFile(user.ProfilePhotoPath);

                    user.ProfilePhotoPath = null;
                }

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    return OperationResult.Failure(FormatIdentityErrors(updateResult.Errors));
                }

                // Remove user from roles
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Any())
                {
                    await _userManager.RemoveFromRolesAsync(user, roles);
                }

                return OperationResult.Succeeded();
            }
            catch (Exception)
            {
                return OperationResult.Failure(Global.Failed);
            }
        }

        public async Task<UserHeaderDto> GetUserBasicInfoAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null) return null;

            return new UserHeaderDto
            {
                FullName = user.FullName,
                Gender = user.Gender,
                ProfilePhotoPath = string.IsNullOrEmpty(user.ProfilePhotoPath)
                    ? (user.Gender == Gender.Male
                        ? "/assets/media/avatars/3d_Male.jpg"
                        : "/assets/media/avatars/3d_Female.jpg")
                    : user.ProfilePhotoPath
            };
        }

        public async Task<MyProfileDto> GetMyProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return user != null
                ? _mapper.Map<MyProfileDto>(user)
                : new MyProfileDto();
        }

        public async Task<OperationResult> EditMyProfileAsync(MyProfileDto input)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(input.Id);
                if (user == null)
                    return OperationResult.NotFound(Global.UserNotFound);

                _mapper.Map(input, user);

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    return OperationResult.Failure(FormatIdentityErrors(updateResult.Errors));
                }

                return OperationResult.Succeeded();
            }
            catch (Exception)
            {
                return OperationResult.Failure(Global.Failed);
            }
        }

        public async Task<OperationResult> ChangePasswordAsync(string userId, ChangePasswordDto input)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return OperationResult.NotFound(Global.UserNotFound);

            var changeResult = await _userManager.ChangePasswordAsync(user, input.CurrentPassword, input.NewPassword);
            if (!changeResult.Succeeded)
            {
                return OperationResult.Failure(FormatIdentityErrors(changeResult.Errors));
            }

            return OperationResult.Succeeded();
        }

        private static string FormatIdentityErrors(IEnumerable<IdentityError> errors)
        {
            return string.Join("<br>", errors.Select(e => e.Description));
        }

        private async Task<OperationResult> AssignUserRoleAsync(ApplicationUser user, int roleId)
        {
            var result = new OperationResult();

            var currentRoles = await _userManager.GetRolesAsync(user);
            var newRole = await _roleManager.FindByIdAsync(roleId.ToString());

            if (newRole == null)
            {
                result.Message = Global.RoleNotFound;
                return result;
            }

            if (currentRoles.Contains(newRole.Name))
            {
                result.Success = true;
                return result;
            }

            if (currentRoles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                if (!removeResult.Succeeded)
                {
                    result.Message = FormatIdentityErrors(removeResult.Errors);
                    return result;
                }
            }

            var addResult = await _userManager.AddToRoleAsync(user, newRole.Name);
            if (!addResult.Succeeded)
            {
                result.Message = FormatIdentityErrors(addResult.Errors);
                return result;
            }

            result.Success = true;
            return result;
        }

        private async Task<string> GenerateUniqueDeletedUsernameAsync(UserManager<ApplicationUser> userManager, ApplicationUser user)
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var baseUsername = $"{user.UserName}_ID{user.Id}_deleted_{timestamp}";
            var newUsername = baseUsername;
            int attempt = 1;

            while (await userManager.FindByNameAsync(newUsername) != null)
            {
                newUsername = $"{baseUsername}_{attempt++}";
            }

            return newUsername;
        }
    }
}
