using Infrastructre.Dtos.Notifications;
using Infrastructre.Dtos.Course;

namespace WebApp.ViewModel.Notification
{
    public class CreateNotificationVM
    {
        public CreateNotificationDto Notification { get; set; }
        public List<CourseNameDto> Courses { get; set; }
    }
}
