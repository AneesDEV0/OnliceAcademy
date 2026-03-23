
using Infrastructre.Dtos.OtpCode;

namespace Infrastructre.Dtos.StudentAccount
{
    public record RegisterStudentResponseDto(
        StudentProfileDto StudentProfileDto,
        SMSSendResultMessageDto SMSSendResultMessage);
}
