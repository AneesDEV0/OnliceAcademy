using Infrastructre.Constants;
using Infrastructre.MvcResources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Dtos.Module
{
    public class CreateEditModuleDto
    {
        [Display(Name = "Id", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int Id { get; set; }

        [Display(Name = "ModuleTitle", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [StringLength(ApplicationConstant.MaxStringName, MinimumLength = ApplicationConstant.MinStringName, ErrorMessageResourceName = "StringLengthValidation", ErrorMessageResourceType = typeof(Global))]
        public string ModuleTitle { get; set; }

        [Display(Name = "ModuleOrder", ResourceType = typeof(Global))]
        [Range(1, int.MaxValue, ErrorMessageResourceName = "OrderMustBeGreaterThanZero", ErrorMessageResourceType = typeof(Global))]
        public int? ModuleOrder { get; set; }

        public bool IsActive { get; set; }
        
        [Display(Name = "Course", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int CourseId { get; set; }

    }
}
