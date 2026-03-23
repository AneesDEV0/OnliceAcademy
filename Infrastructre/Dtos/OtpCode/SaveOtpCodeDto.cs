
using Data.Enums;

namespace Infrastructre.Dtos.OtpCode
{
    public class SaveOtpCodeDto
    {
        public required string PhoneNumber { get; set; }

        public required string Otp { get; set; }

        public required DateTime ExpiryTime { get; set; }

        public required OtpCodeVerifyType OtpCodeVerifyType { get; set; }
    }
}
