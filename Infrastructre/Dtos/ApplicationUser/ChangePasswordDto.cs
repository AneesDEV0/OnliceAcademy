using Infrastructre.MvcResources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Dtos.ApplicationUser
{
    public class ChangePasswordDto
    {
        [Display(Name = "CurrentPassword", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string CurrentPassword { get; set; }

        [Display(Name = "NewPassword", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string NewPassword { get; set; }

        [Display(Name = "ConfirmPassword", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [Compare("NewPassword", ErrorMessageResourceName = "ComparePassword", ErrorMessageResourceType = typeof(Global))]
        public string ConfirmPassword { get; set; }
    }
}
