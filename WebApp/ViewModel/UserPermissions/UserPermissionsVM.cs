using Data.Constants;
using Infrastructre.Dtos.ApplicationRole;

namespace WebApp.ViewModel.UserPermissions
{
    public class UserPermissionsVM
    {
        public IEnumerable<ApplicationRoleDto> Roles { get; set; }

        public List<PermissionGroup> PermissionGroups { get; set; } = [];

        public List<string> SelectedPermissions { get; set; } = [];

        public int SelectedRoleId { get; set; }
    }
}
