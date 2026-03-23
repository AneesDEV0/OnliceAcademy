using Infrastructre.Constants;
using Infrastructre.MvcResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.Notifications
{
    public class CreateNotificationDto
    {
        [Display(Name = "Title", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [StringLength(ApplicationConstant.MaxStringName, MinimumLength = ApplicationConstant.MinStringName, ErrorMessageResourceName = "StringLengthValidation", ErrorMessageResourceType = typeof(Global))]
        public string Title { get; set; }

        [Display(Name = "NotificationBody", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string Body { get; set; } = string.Empty;

        [Display(Name = "SelectTheTarget", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int? SendTo { get; set; }

        public int? CourseId { get; set; }
    }
}
