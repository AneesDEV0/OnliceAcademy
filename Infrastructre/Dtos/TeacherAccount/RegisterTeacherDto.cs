using Data.Enums;
using Infrastructure.ApiResources;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.TeacherAccount
{
    public class RegisterTeacherDto
    {
        [Display(Name = "FullName", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public string FullName { get; set; }

        [Display(Name = "PhoneNumber", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        [Phone(ErrorMessageResourceName = "InvalidPhoneFormat", ErrorMessageResourceType = typeof(ApiResources))]
        public string PhoneNumber { get; set; }

        [Display(Name = "Password", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public string Password { get; set; }

        [Display(Name = "Gender", ResourceType = typeof(ApiResources))]
        public Gender? Gender { get; set; }

        public string? Bio { get; set; }

        public string? Qualification { get; set; }

        public string? Specialization { get; set; }

        public string? ExperienceYears { get; set; }

        public string? SchoolName { get; set; }

        public string? WhatsAppLink { get; set; }

        public IFormFile? Photo { get; set; }

        public IFormFile? ResumeFile { get; set; }

        [Display(Name = "City", ResourceType = typeof(ApiResources))]
        public int? CityId { get; set; }
    }
}