using Infrastructre.Dtos.Course;
using Infrastructre.MvcResources;
using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModel.Subscription
{
    public class AssignSubscriptionVM
    {
        [Display(Name = "Student", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int? StudentId { get; set; }
        [Display(Name = "Course", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int? CourseId { get; set; }
        public List<CourseNameDto> Courses { get; set; } = new();
    }
}
