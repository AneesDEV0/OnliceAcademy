
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.Location
{
    public class UpdateLocationRequestDto
    {
        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }
    }
}
