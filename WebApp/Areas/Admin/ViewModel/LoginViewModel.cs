using System.ComponentModel.DataAnnotations;
using Infrastructre.MvcResources;
namespace WebApp.Areas.Admin.ViewModel
{
    public class LoginViewModel
    {
        [Display(Name = "UserName", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string UserName { get; set; }


        [Display(Name = "Password", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string Password { get; set; }

        public string? ReturnUrl { get; set; }

        //public bool RememberMe { get; set; }
    }
}
