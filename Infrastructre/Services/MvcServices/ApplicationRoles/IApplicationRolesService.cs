using Infrastructre.Dtos.ApplicationRole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices.ApplicationRoles
{
    public interface IApplicationRolesService
    {
        Task<PagedResultDto<List<ApplicationRoleDto>>> GetAllAsync(PagedResultRequestDto<ApplicationRoleDto> input);
        Task<CreateEditApplicationRoleDto> GetByIdOrDefaultAsync(int id);
        Task<OperationResult> CreateAsync(CreateEditApplicationRoleDto input);
        Task<OperationResult> UpdateAsync(CreateEditApplicationRoleDto input);
        Task<OperationResult> DeleteAsync(int id);
    }
}
