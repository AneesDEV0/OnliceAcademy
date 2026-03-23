
using Infrastructure.ApiResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.StudentAccount
{
    public class LoginStudentDto
    {
        [Display(Name = "PhoneNumber", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        [Phone(ErrorMessageResourceName = "InvalidPhoneFormat", ErrorMessageResourceType = typeof(ApiResources))]
        public required string PhoneNumber { get; set; }

        [Display(Name = "Password", ResourceType = typeof(ApiResources))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ApiResources))]
        public required string Password { get; set; }

        [Required]
        public required string DeviceGUID { get; set; }

        [Required]
        public required string FCMToken { get; set; }

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }
    }
}
