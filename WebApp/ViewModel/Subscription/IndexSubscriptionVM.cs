using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Dtos.Course;

namespace WebApp.ViewModel.Subscription
{
    public class IndexSubscriptionVM
    {
        public List<CourseNameDto> Courses { get; set; }
        public string? Status { get; set; }
    }
}
