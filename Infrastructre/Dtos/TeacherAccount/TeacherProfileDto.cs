using Data.Enums;
using Infrastructre.Dtos.City;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.GeneralMvcDto;

namespace Infrastructre.Dtos.TeacherAccount
{
    public class TeacherProfileDto : SearchDto
    {
        public int Id { get; set; }

        public string PhoneNumber { get; set; }

        public string FullName { get; set; }

        public Gender? Gender { get; set; }

        public bool? IsActive { get; set; }

        public bool? PhoneNumberConfirmed { get; set; }

        public DateTime DateCreated { get; set; }

        public string? ProfilePhotoPath { get; set; }

        public string? Bio { get; set; }
        public string? Qualification { get; set; }
        public string? Specialization { get; set; }
        public string? ExperienceYears { get; set; }
        public string? SchoolName { get; set; }
        public string? WhatsAppLink { get; set; }
        public string? ResumeFilePath { get; set; }

        public int? CityId { get; set; }
        public CityDto? City { get; set; }
        public IEnumerable<CourseDto>? Courses { get; set; }
    }
}