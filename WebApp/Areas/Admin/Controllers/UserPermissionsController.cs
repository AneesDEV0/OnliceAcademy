using Data.Constants;
using Data.DbContext;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.ApplicationRole;
using Infrastructre.MvcResources;
using Infrastructre.Services.PermissionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.ViewModel.UserPermissions;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserPermissionsController : Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPermissionService _permissionService;

        public UserPermissionsController(
            ApplicationDbContext dbContext,
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IPermissionService permissionService)
        {
            _dbContext = dbContext;
            _roleManager = roleManager;
            _userManager = userManager;
            _permissionService = permissionService;
        }

        [Authorize(Policy = UsersPermissions.View)]
        public async Task<IActionResult> Index()
        {
            var selectedRole = await _roleManager.FindByNameAsync(RoleNames.Admin);

            var selectedRoleId = selectedRole?.Id ?? 0;

            var selectedPermissions = await GetPermissionsForRoleAsync(selectedRoleId);

            var roles = await _dbContext.Roles
                .AsNoTracking()
                .Where(r => r.Name != RoleNames.SuperAdmin)
                .Where(r => r.Name != RoleNames.Student)
                .Select(role => new ApplicationRoleDto
                {
                    Id = role.Id,
                    Name = role.Name ?? string.Empty
                })
                .ToListAsync();

            return View(new UserPermissionsVM
            {
                Roles = roles,
                PermissionGroups = GetGroupedPermissions(),
                SelectedPermissions = selectedPermissions,
                SelectedRoleId = selectedRoleId
            });
        }

        [Authorize(Policy = UsersPermissions.View)]
        [HttpGet]
        public async Task<IActionResult> GetPermissionsByRoleId(int roleId)
        {
            var permissions = await GetPermissionsForRoleAsync(roleId); // Return List<string>

            return Json(permissions);
        }

        [Authorize(Policy = UsersPermissions.Edit)]
        [HttpPost]
        public async Task<IActionResult> SaveRolePermissions(int roleId, List<string> permissions)
        {
            if (roleId <= 0)
                return BadRequest(Global.EmptyInput);

            await using var tx = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var role = await _dbContext.Roles
                    .Include(r => r.RolePermissions)
                    .FirstOrDefaultAsync(r => r.Id == roleId);

                if (role == null)
                    return NotFound(Global.RoleNotFound);

                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);

                await Task.WhenAll(
                    usersInRole.Select(u => _permissionService.InvalidateUserPermissionCacheAsync(u.Id))
                );

                // Get valid permissions
                var allPermissionNames = await _dbContext.Permissions
                    .Select(p => p.Name)
                    .ToListAsync();

                var selectedPermissions = permissions.Intersect(allPermissionNames).ToList();

                // Remove old
                _dbContext.RolePermissions.RemoveRange(role.RolePermissions);

                // Add new
                var newRolePermissions = await _dbContext.Permissions
                    .Where(p => selectedPermissions.Contains(p.Name))
                    .Select(p => new RolePermission
                    {
                        RoleId = roleId,
                        PermissionId = p.Id
                    })
                    .ToListAsync();

                await _dbContext.RolePermissions.AddRangeAsync(newRolePermissions);
                await _dbContext.SaveChangesAsync();

                await tx.CommitAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                // Log the error (optional)
                return StatusCode(500, Global.ErrorOccured);
            }
        }


        private async Task<List<string>> GetPermissionsForRoleAsync(int roleId)
        {
            return await _dbContext.RolePermissions
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.Permission.Name)
                .ToListAsync();
        }
    }
}
