using Data.Enums;
using Infrastructre.Constants;
using Infrastructre.MvcResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.ApplicationUser
{
    public class CreateEditApplicationUserDto
    {
        [Display(Name = "Id", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int Id { get; set; }

        [Display(Name = "Name", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [StringLength(ApplicationConstant.MaxStringName, MinimumLength = ApplicationConstant.MinStringName, ErrorMessageResourceName = "StringLengthValidation", ErrorMessageResourceType = typeof(Global))]
        public string FullName { get; set; }

        [Display(Name = "UserName", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [StringLength(ApplicationConstant.MaxStringName, MinimumLength = ApplicationConstant.MinStringName, ErrorMessageResourceName = "StringLengthValidation", ErrorMessageResourceType = typeof(Global))]
        public string UserName { get; set; }

        [Display(Name = "UserRole", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int? RoleId { get; set; }

        [Display(Name = "Gender", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public Gender? Gender { get; set; }

        [Display(Name = "Image", ResourceType = typeof(Global))]
        public string? ProfilePhotoPath { get; set; }
        public bool IsActive { get; set; }


        [Display(Name = "Password", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string? Password { get; set; }

        [Display(Name = "ConfirmPassword", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [Compare("Password", ErrorMessageResourceName = "ComparePassword", ErrorMessageResourceType = typeof(Global))]
        public string? ConfirmPassword { get; set; }
    }
}
