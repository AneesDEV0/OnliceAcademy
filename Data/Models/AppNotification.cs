
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Data.Enums;

namespace Data.Models
{
    public class AppNotification
    {
        [Key, Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Title { get; set; }

        public string Body { get; set; }

        public NotificationType Type { get; set; }

        public string? DataId { get; set; } // For navigation purposes, e.g., subject ID

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;

        public int StudentProfileId { get; set; }
        public StudentProfile StudentProfile { get; set; }

        public int? TeacherProfileId { get; set; }
        public TeacherProfile TeacherProfile { get; set; }
    }
}
