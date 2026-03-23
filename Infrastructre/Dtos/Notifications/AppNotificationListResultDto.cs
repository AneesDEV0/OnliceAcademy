
namespace Infrastructre.Dtos.Notifications
{
    public class AppNotificationListResultDto
    {
        public int TotalCount { get; set; }

        public int UnreadCount { get; set; }

        public List<AppNotificationDto> AppNotifications { get; set; }
    }
}
