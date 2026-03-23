using Data.Enums;
using Infrastructre.Dtos.Categories;
using Infrastructre.Dtos.Content;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices.Contents
{
    public interface IContentsService
    {
        Task<PagedResultDto<List<ContentDto>>> GetAllAsync(PagedResultRequestDto<ContentDto> input);

        Task<List<LightCategoryDto>> GetCategoriesAsync();

        Task<List<CourseNameDto>> GetCoursesAsync(int? categoryId);

        Task<List<LightModuleDto>> GetModulesAsync();

        Task<List<ModuleDto>> GetModulesByCourseIdAsync(int courseId);

        Task<CreateEditContentDto> GetByIdOrDefaultAsync(int id);

        Task<OperationResult> CreateAsync(CreateEditContentDto input);

        Task<OperationResult> EditAsync(CreateEditContentDto input);

        Task<OperationResult> DeleteAsync(int id);

    }
}
