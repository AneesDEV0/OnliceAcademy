using Data.DbContext;
using Data.Models.IdentityModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace Infrastructre.Services.PermissionService
{
    public class PermissionService : IPermissionService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;

        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(60);

        public PermissionService(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IMemoryCache cache)
        {
            _userManager = userManager;
            _context = context;
            _cache = cache;
        }


        public async Task<bool> HasPermissionAsync(ClaimsPrincipal userPrincipal, string permission)
        {
            var userPermissions = await GetPermissionsByUserAsync(userPrincipal);

            return userPermissions.Contains(permission, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<List<string>> GetPermissionsByUserAsync(ClaimsPrincipal userPrincipal)
        {
            var user = await _userManager.GetUserAsync(userPrincipal);
            if (user is null)
                return [];

            var cacheKey = GetCacheKey(user.Id);

            if (_cache.TryGetValue(cacheKey, out List<string>? cachedPermissions))
            {
                return cachedPermissions ?? [];
            }

            var userRoles = await _userManager.GetRolesAsync(user);

            var permissions = await _context.RolePermissions
                .Where(rp => userRoles.Contains(rp.Role.Name!))
                .Select(rp => rp.Permission.Name)
                .Distinct()
                .ToListAsync();

            _cache.Set(cacheKey, permissions, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(30),
                AbsoluteExpirationRelativeToNow = CacheDuration
            });

            return permissions;
        }

        public Task InvalidateUserPermissionCacheAsync(int userId)
        {
            _cache.Remove(GetCacheKey(userId));
            return Task.CompletedTask;
        }

        private static string GetCacheKey(int userId) => $"user_permissions_{userId}";
    }
}
