using Data.Models.IdentityModels;
using Infrastructre.Dtos.Auth;
using System.Security.Claims;

namespace Infrastructre.Services.ApiServices.JwtService
{
    public interface IJwtService
    {
        public Task<AccessTokenDto> GenerateAccessToken(ApplicationUser user, int? expiryMinutes = null);
        
        public RefreshTokenDto GenerateRefreshToken();

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string accessToken);
    }
}
