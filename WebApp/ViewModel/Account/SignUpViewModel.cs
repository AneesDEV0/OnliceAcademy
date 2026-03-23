using Infrastructre.MvcResources;
using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModel.Account
{
    public class SignUpViewModel
    {
        [Display(Name = "UserType", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string AccountType { get; set; }

        [Display(Name = "Name", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string FullName { get; set; }

        [Display(Name = "Email", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [EmailAddress(ErrorMessageResourceName = "InvalidEmail", ErrorMessageResourceType = typeof(Global))]
        public string Email { get; set; }

        [Display(Name = "Password", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [MinLength(8, ErrorMessageResourceName = "PasswordHint", ErrorMessageResourceType = typeof(Global))]
        public string Password { get; set; }

        [Display(Name = "ConfirmPassword", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [Compare("Password", ErrorMessageResourceName = "PasswordMismatch", ErrorMessageResourceType = typeof(Global))]
        public string ConfirmPassword { get; set; }

        [Display(Name = "Gender", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public Data.Enums.Gender? Gender { get; set; }
    }
}
