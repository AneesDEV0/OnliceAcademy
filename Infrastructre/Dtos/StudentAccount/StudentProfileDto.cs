using Data.Enums;
using Infrastructre.Dtos.City;
using Infrastructre.Dtos.GeneralMvcDto;
using Infrastructre.Dtos.Location;
using Infrastructre.Dtos.UserDevice;

namespace Infrastructre.Dtos.StudentAccount
{
    public class StudentProfileDto : SearchDto
    {
        public int Id { get; set; }

        public string PhoneNumber { get; set; }

        public string FullName { get; set; }

        public Gender? Gender { get; set; }

        public bool? IsActive { get; set; }

        public bool? PhoneNumberConfirmed { get; set; }

        public DateTime DateCreated { get; set; }

        public UserDeviceDto UserDevice { get; set; }

        public string? ProfilePhotoPath { get; set; }

        public string SchoolName { get; set; }

        public string SchoolAddress { get; set; }

        public DateTime BirthDate { get; set; }

        public IEnumerable<LocationDto>? Locations { get; set; }

        public int? CountryId { get; set; }
        public int? CityId { get; set; }
        public CityDto? City { get; set; }
        
    }
}
