
namespace Infrastructre.Dtos.Location
{
    public class LocationDto
    {
        public int Id { get; set; }

        public int StudentProfileId { get; set; }

        public DateTime DateCreated { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}
