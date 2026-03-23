
using Data.Enums;
using Infrastructure.ApiResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.StudentAccount
{
    public class RegisterStudentDto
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
        //[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public Gender? Gender { get; set; }

        [Display(Name = "SchoolName", ResourceType = typeof(ApiResources))]
        //[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public string? SchoolName { get; set; }

        [Display(Name = "SchoolAddress", ResourceType = typeof(ApiResources))]
        //[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public string? SchoolAddress { get; set; }

        //[Display(Name = "BirthDate", ResourceType = typeof(ApiResources))]
        //[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public DateTime? BirthDate { get; set; }

        [Required]
        public required string DeviceGUID { get; set; }

        [Required]
        public required string FCMToken { get; set; }

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

        [Display(Name = "City", ResourceType = typeof(ApiResources))]
        public int? CityId { get; set; }
    }

}
