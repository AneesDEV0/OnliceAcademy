
using Infrastructure.ApiResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.Auth
{
    public class ResetPasswordRequestDto
    {
        [Display(Name = "PhoneNumber", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        [Phone(ErrorMessageResourceName = "InvalidPhoneFormat", ErrorMessageResourceType = typeof(ApiResources))]
        public string PhoneNumber { get; set; }

        [Display(Name = "NewPassword", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public string NewPassword { get; set; }
    }
}
