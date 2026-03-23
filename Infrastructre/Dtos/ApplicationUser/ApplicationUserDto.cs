
using Data.Enums;
using Infrastructre.Dtos.GeneralMvcDto;

namespace Infrastructre.Dtos.ApplicationUser
{
    public class ApplicationUserDto : SearchDto
    {
        public int Id { get; set; }
        public string? ProfilePhotoPath { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public int? RoleId { get; set; }
        public string RoleName { get; set; }
        public Gender? Gender { get; set; }
        public bool? IsActive { get; set; }

        public bool PhoneNumberConfirmed { get; set; }
        public DateTime DateCreated { get; set; }

        //for studant profile 
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
    }
}
