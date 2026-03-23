
namespace Data.Models
{
    public class UserDevice 
    {
        public int Id { get; set; }

        public int StudentProfileId { get; set; }

        public StudentProfile StudentProfile { get; set; }

        public required string DeviceGUID { get; set; }

        public string? FCMToken { get; set; }

        public DateTime? LastLogin { get; set; }
    }
}
