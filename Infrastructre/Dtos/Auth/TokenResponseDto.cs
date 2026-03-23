namespace Infrastructre.Dtos.Auth
{
    public record TokenResponseDto(
        AccessTokenDto AccessTokenDto,
        RefreshTokenDto RefreshTokenDto);
}
