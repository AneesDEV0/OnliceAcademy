using Infrastructre.Dtos.ApplicationRole;
using Infrastructre.Dtos.ApplicationUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices.ApplicationUsers
{
	public interface IApplicationUsersService
	{
		Task<PagedResultDto<List<ApplicationUserDto>>> GetAllAsync(PagedResultRequestDto<ApplicationUserDto> input);
		Task<CreateEditApplicationUserDto> GetByIdOrDefaultAsync(int id);
		Task<List<ApplicationRoleDto>> GetRolesAsync();
		Task<string?> GetCurrentUserFullNameAsync();
		Task<OperationResult> CreateAsync(CreateEditApplicationUserDto input);
		Task<OperationResult> UpdateAsync(CreateEditApplicationUserDto input);
		Task<OperationResult> ToggleActivationAsync(int id);
		Task<OperationResult> DeleteAsync(int id);
		Task<MyProfileDto> GetMyProfileAsync(string userId);
		Task<OperationResult> EditMyProfileAsync(MyProfileDto input);
		Task<OperationResult> ChangePasswordAsync(string userId, ChangePasswordDto input);
        Task<UserHeaderDto> GetUserBasicInfoAsync(int userId);
    }
}
