
namespace Infrastructre.Dtos.Auth
{
    public record AccessTokenDto(string JwtToken, DateTime Expires);
}
