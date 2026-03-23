
namespace Infrastructre.Dtos.Location
{
    public class NewLocationDto
    {
        public required int StudentProfileId { get; set; }

        public required double Latitude { get; set; }

        public required double Longitude { get; set; }
    }
}
