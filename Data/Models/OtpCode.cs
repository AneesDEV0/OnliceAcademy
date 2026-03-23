using Data.Enums;

namespace Data.Models
{
    public class OtpCode
    {
        public int Id { get; set; }

        public string PhoneNumber { get; set; }

        public string Otp { get; set; }

        public DateTime ExpiryTime { get; set; }

        public OtpCodeVerifyType OtpCodeVerifyType { get; set; }

        public bool IsVerifyComplete { get; set; } = false;
    }
}
