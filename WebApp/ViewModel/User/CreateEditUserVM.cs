using Infrastructre.Dtos.ApplicationRole;
using Infrastructre.Dtos.ApplicationUser;

namespace WebApp.ViewModel.User
{
    public class CreateEditUserVM
    {
        public CreateEditApplicationUserDto User { get; set; }
        public List<ApplicationRoleDto> Roles { get; set; }
    }
}
