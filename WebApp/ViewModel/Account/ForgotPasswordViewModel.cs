using Infrastructre.MvcResources;
using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModel.Account
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessageResourceType = typeof(Global), ErrorMessageResourceName = "Required")]
        [EmailAddress(ErrorMessageResourceType = typeof(Global), ErrorMessageResourceName = "InvalidEmail")]
        [Display(Name = "Email", ResourceType = typeof(Global))]
        public string Email { get; set; } = string.Empty;
    }
}
