using Infrastructre.Dtos.OtpCode;

namespace Infrastructre.Dtos.TeacherAccount
{
    public record RegisterTeacherResponseDto(
        TeacherProfileDto TeacherProfileDto,
        SMSSendResultMessageDto SMSSendResultMessage);
}