using Infrastructre.Dtos.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices.Modules
{
    public interface IModulesService
    {
        Task<PagedResultDto<List<ModuleDto>>> GetAllByCourseIdAsync(PagedResultRequestDto<ModuleDto> input);
        Task<OperationResult> CreateAsync(CreateEditModuleDto input);
        Task<OperationResult> EditAsync(CreateEditModuleDto input);
        Task<OperationResult> ToggleActivationAsync(int id);
        Task<OperationResult> DeleteAsync(int id);
        Task<CreateEditModuleDto> GetByIdOrDefaultAsync(int id);
    }
}
