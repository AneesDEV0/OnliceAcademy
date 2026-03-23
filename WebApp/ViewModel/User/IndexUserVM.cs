using Infrastructre.Dtos.ApplicationRole;

namespace WebApp.ViewModel.User
{
    public class IndexUserVM
    {
        public List<ApplicationRoleDto> Roles { get; set; }
		public string? CurrentUserFullName { get; set; }

	}
}
