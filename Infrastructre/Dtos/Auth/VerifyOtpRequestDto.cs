using Data.Enums;
using Infrastructure.ApiResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.Auth
{
    public class VerifyOtpRequestDto
    {
        [Display(Name = "PhoneNumber", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        [Phone(ErrorMessageResourceName = "InvalidPhoneFormat", ErrorMessageResourceType = typeof(ApiResources))]
        public string PhoneNumber { get; set; }

        [Display(Name = "VerificationCode", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public string OtpCode { get; set; }

        [Required]
        public OtpCodeVerifyType VerifyType { get; set; } = OtpCodeVerifyType.VerifyPhoneNumber;
    }
}
