using System.Security.Claims;

namespace Infrastructre.Services.PermissionService
{
    public interface IPermissionService
    {
       public Task<List<string>> GetPermissionsByUserAsync(ClaimsPrincipal userPrincipal);
        
       public Task<bool> HasPermissionAsync(ClaimsPrincipal userPrincipal, string permission);

       public Task InvalidateUserPermissionCacheAsync(int userId);
    }
}
