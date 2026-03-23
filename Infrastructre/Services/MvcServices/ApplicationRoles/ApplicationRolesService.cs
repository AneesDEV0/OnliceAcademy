using AutoMapper;
using Data.Constants;
using Data.DbContext;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.ApplicationRole;
using Infrastructre.Extensions;
using Infrastructre.MvcResources;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace Infrastructre.Services.MvcServices.ApplicationRoles
{
    public class ApplicationRolesService : IApplicationRolesService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private static readonly string[] ExcludedRoles = { RoleNames.Student, RoleNames.SuperAdmin };

        public ApplicationRolesService
            (ApplicationDbContext dbContext,
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IMapper mapper)
        {
            _dbContext = dbContext;
            _roleManager = roleManager;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<PagedResultDto<List<ApplicationRoleDto>>> GetAllAsync(PagedResultRequestDto<ApplicationRoleDto> input)
        {
            IQueryable<ApplicationRole> roles = _roleManager.Roles
                .AsNoTracking()
                .Where(x => !ExcludedRoles.Contains(x.Name))
                .WhereIf(!string.IsNullOrWhiteSpace(input.SearchValue.Keyword),
                    x => x.Name.Contains(input.SearchValue.Keyword));

            if (!(string.IsNullOrEmpty(input.SortColumn) && string.IsNullOrEmpty(input.SortColumnDirection)))
                roles = roles.OrderBy(string.Concat(input.SortColumn, " ", input.SortColumnDirection));

            return new PagedResultDto<List<ApplicationRoleDto>>()
            {
                Data = _mapper.Map<List<ApplicationRoleDto>>(await roles.Skip(input.Skip).Take(input.PageSize).ToListAsync()),
                TotalCount = await roles.CountAsync()
            };
        }

        public async Task<CreateEditApplicationRoleDto> GetByIdOrDefaultAsync(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null || ExcludedRoles.Contains(role.Name))
                return new CreateEditApplicationRoleDto();

            return _mapper.Map<CreateEditApplicationRoleDto>(role);
        }

        public async Task<OperationResult> CreateAsync(CreateEditApplicationRoleDto input)
        {
            var result = new OperationResult();
            try
            {
                if (await _roleManager.RoleExistsAsync(input.Name))
                {
                    result.Message = Global.RoleAlreadyExists;
                    return result;
                }

                var role = _mapper.Map<ApplicationRole>(input);

                var createResult = await _roleManager.CreateAsync(role);
                if (!createResult.Succeeded)
                {
                    result.Message = string.Join("<br>", createResult.Errors.Select(e => e.Description));
                    return result;
                }

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> UpdateAsync(CreateEditApplicationRoleDto input)
        {
            var result = new OperationResult();

            try
            {
                var role = await _roleManager.FindByIdAsync(input.Id.ToString());
                if (role == null)
                {
                    result.Message = Global.RoleNotFound;
                    return result;
                }

                if (ExcludedRoles.Contains(role.Name))
                {
                    result.Message = Global.CannotModifyRole;
                    return result;
                }

                var existingRole = await _roleManager.FindByNameAsync(input.Name);
                if (existingRole != null && existingRole.Id != role.Id)
                {
                    result.Message = Global.RoleAlreadyExists;
                    return result;
                }

                role.Name = input.Name;

                var updateResult = await _roleManager.UpdateAsync(role);
                if (!updateResult.Succeeded)
                {
                    result.Message = string.Join("<br>", updateResult.Errors.Select(e => e.Description));
                    return result;
                }

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var result = new OperationResult();
            try
            {
                var role = await _roleManager.FindByIdAsync(id.ToString());
                if (role == null)
                {
                    result.Message = Global.RoleNotFound;
                    return result;
                }

                if (ExcludedRoles.Contains(role.Name))
                {
                    result.Message = Global.CannotDeleteRole;
                    return result;
                }

                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
                if (usersInRole.Any())
                {
                    result.Message = Global.CannotDeleteRoleAssignedToUsers;
                    return result;
                }

                // Remove all permissions for this role to prevent FK conflict
                var rolePermissions = _dbContext.RolePermissions.Where(rp => rp.RoleId == role.Id);
                _dbContext.RolePermissions.RemoveRange(rolePermissions);


                var deleteResult = await _roleManager.DeleteAsync(role);
                if (!deleteResult.Succeeded)
                {
                    result.Message = string.Join("<br>", deleteResult.Errors.Select(e => e.Description));
                    return result;
                }

                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }
    }
}
