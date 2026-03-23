using Infrastructre.Dtos.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices.Categories
{
    public interface ICategoriesService
    {
        Task<PagedResultDto<List<CategoryDto>>> GetAllAsync(PagedResultRequestDto<CategoryDto> input);
        Task<CreateEditCategoryDto> GetByIdOrDefaultAsync(int id);
        Task<OperationResult> CreateAsync(CreateEditCategoryDto input);
        Task<OperationResult> EditAsync(CreateEditCategoryDto input);
        Task<OperationResult> ToggleActivationAsync(int id);
        Task<OperationResult> DeleteAsync(int id);

    }
}
