
using Data.Enums;

namespace Infrastructre.Dtos.StudentAccount
{
    public class UpdateStudentProfileDto
    { 
        public string? FullName { get; set; }

        public Gender? Gender { get; set; }

        public string? SchoolName { get; set; }

        public string? SchoolAddress { get; set; }

        public DateTime? BirthDate { get; set; }

        public int? CityId { get; set; }
    }
}
