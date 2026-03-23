using Infrastructre.MvcResources;
using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModel.Account
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessageResourceType = typeof(Global), ErrorMessageResourceName = "Required")]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessageResourceType = typeof(Global),    ErrorMessageResourceName = "Required")]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessageResourceType = typeof(Global), ErrorMessageResourceName = "Required")]
        [MinLength(8, ErrorMessageResourceType = typeof(Global), ErrorMessageResourceName = "PasswordHint")]
        [DataType(DataType.Password)]
        [Display(Name = "NewPassword", ResourceType = typeof(Global))]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessageResourceType = typeof(Global), ErrorMessageResourceName = "Required")]
        [DataType(DataType.Password)]
        [Display(Name = "ConfirmPassword", ResourceType = typeof(Global))]
        [Compare("NewPassword", ErrorMessageResourceType = typeof(Global), ErrorMessageResourceName = "ComparePassword")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}

