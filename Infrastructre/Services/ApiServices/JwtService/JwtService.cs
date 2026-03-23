
using Data.Constants;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.Auth;
using Infrastructre.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructre.Services.ApiServices.JwtService
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly UserManager<ApplicationUser> _userManager;

        public JwtService(IOptions<JwtSettings> jwtSettings, UserManager<ApplicationUser> userManager)
        {
            _jwtSettings = jwtSettings.Value;
            _userManager = userManager;
        }

        public async Task<AccessTokenDto> GenerateAccessToken(ApplicationUser user, int? expiryMinutes = null)
        {
            var securityStamp = await _userManager.GetSecurityStampAsync(user);

            var authClaims = new[] {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim("security_stamp", securityStamp),
            };

            var authSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var credentials = new SigningCredentials(
                authSigningKey, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow
                .AddMinutes(expiryMinutes ?? _jwtSettings.ExpiryMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                expires: expires,
                claims: authClaims,
                signingCredentials: credentials
            );

            return new AccessTokenDto(
                new JwtSecurityTokenHandler().WriteToken(token),
                expires);
        }

        public RefreshTokenDto GenerateRefreshToken()
        {
            var randomBytes = new byte[64];

            using var rng = RandomNumberGenerator.Create();

            rng.GetBytes(randomBytes);

            var refreshToken = Convert.ToBase64String(randomBytes);

            var expires = DateTime.UtcNow.AddDays(30);

            return new RefreshTokenDto(refreshToken, expires);
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string accessToken)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false, // allow expired token
                ClockSkew = TimeSpan.Zero,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_jwtSettings.SecretKey))
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var principal = tokenHandler
                    .ValidateToken(accessToken,
                    tokenValidationParameters, out var securityToken);

                return securityToken is JwtSecurityToken jwtToken &&
                       jwtToken.Header.Alg
                       .Equals(SecurityAlgorithms.HmacSha256,
                       StringComparison.InvariantCultureIgnoreCase)
                    ? principal
                    : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
