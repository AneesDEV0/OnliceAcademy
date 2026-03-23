
namespace Infrastructre.Dtos.UserDevice
{
    public class NewUserDeviceDto
    {
        public required int StudentProfileId { get; set; }

        public required string DeviceGUID { get; set; }

        public string? FCMToken { get; set; }
    }
}
