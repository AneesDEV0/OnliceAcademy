using Data.Enums;
using Infrastructre.Constants;
using Infrastructre.MvcResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.Course
{
    public class CreateEditCourseDto
    {
        [Display(Name = "Id", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int Id { get; set; }

        [Display(Name = "Name", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [StringLength(ApplicationConstant.MaxStringName, MinimumLength = ApplicationConstant.MinStringName, ErrorMessageResourceName = "StringLengthValidation", ErrorMessageResourceType = typeof(Global))]
        public string Name { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Global))]
        [StringLength(ApplicationConstant.MaxStringName, MinimumLength = ApplicationConstant.MinStringName, ErrorMessageResourceName = "StringLengthValidation", ErrorMessageResourceType = typeof(Global))]
        public string? Description { get; set; } = string.Empty;

        [Display(Name = "CoursePhoto", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string? CoursePhotoPath { get; set; }

        [Display(Name = "TeacherName", ResourceType = typeof(Global))]
        [StringLength(ApplicationConstant.MaxStringName, MinimumLength = ApplicationConstant.MinStringName, ErrorMessageResourceName = "StringLengthValidation", ErrorMessageResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string TeacherName { get; set; }

        [Display(Name = "TeacherPhoto", ResourceType = typeof(Global))]
        public string? TeacherPhotoPath { get; set; }


        [Display(Name = "Price", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public decimal? Price { get; set; }

        [Display(Name = "WhatsAppLink", ResourceType = typeof(Global))]
        public string? WhatsAppLink { get; set; }

        [Display(Name = "Category", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int? CategoryId { get; set; }

        [Display(Name = "DurationInMonths", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [Range(1, 24, ErrorMessageResourceName = "Range", ErrorMessageResourceType = typeof(Global))]
        public int? DurationInMonths { get; set; } = 12;

    }
}
