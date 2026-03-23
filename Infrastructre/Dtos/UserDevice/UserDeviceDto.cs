
namespace Infrastructre.Dtos.UserDevice
{
    public class UserDeviceDto
    {
        public int Id { get; set; }

        public int StudentProfileId { get; set; }

        public string DeviceGUID { get; set; }

        public string? FCMToken { get; set; }

        public DateTime? LastLogin { get; set; }
    }
}
