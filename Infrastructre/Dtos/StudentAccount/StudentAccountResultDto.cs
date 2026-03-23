
using Infrastructre.Dtos.Auth;

namespace Infrastructre.Dtos.StudentAccount
{
    public record StudentAccountResultDto(
        StudentProfileDto StudentProfileDto,
        AccessTokenDto AuthTokenDto,
        RefreshTokenDto RefreshTokenDto,
        bool IsPhoneNumberVerified
        );
}
