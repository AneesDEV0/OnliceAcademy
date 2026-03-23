
using Infrastructure.ApiResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.Auth
{
    public class ChangePasswordRequestDto
    {
        [Display(Name = "CurrentPassword", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public string CurrentPassword { get; set; }

        [Display(Name = "NewPassword", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public string NewPassword { get; set; }
    }
}
