using Data.Enums;
using Microsoft.AspNetCore.Http;

namespace Infrastructre.Dtos.TeacherAccount
{
    public class UpdateTeacherProfileDto
    {
        public string? FullName { get; set; }
        public Gender? Gender { get; set; }
        public string? Bio { get; set; }
        public string? Qualification { get; set; }
        public string? Specialization { get; set; }
        public string? ExperienceYears { get; set; }
        public string? SchoolName { get; set; }
        public string? WhatsAppLink { get; set; }

        public int? CityId { get; set; }

        public IFormFile? Photo { get; set; }
        public IFormFile? ResumeFile { get; set; }
    }
}