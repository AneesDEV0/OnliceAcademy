
using Data.Enums;

namespace Infrastructre.Dtos.Notifications
{
    public class AppNotificationDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Body { get; set; }

        public NotificationType Type { get; set; }

        public string? DataId { get; set; }

        public DateTime DateCreated { get; set; }

        public bool IsRead { get; set; }

        public int StudentProfileId { get; set; }
    }
}
