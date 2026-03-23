
namespace Data.Models
{
    public class Location : BaseModel
    {
        public int StudentProfileId { get; set; }

        public StudentProfile StudentProfile { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}
