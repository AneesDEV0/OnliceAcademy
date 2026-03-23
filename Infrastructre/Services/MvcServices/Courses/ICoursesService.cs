using Infrastructre.Dtos.Categories;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Module;

namespace Infrastructre.Services.MvcServices.Courses
{
    public interface ICoursesService
    {
        Task<PagedResultDto<List<CourseDto>>> GetAllAsync(PagedResultRequestDto<CourseDto> input);
        Task<List<CategoryDto>> GetCategoriesAsync();
        Task<CreateEditCourseDto> GetByIdOrDefaultAsync(int id);
        Task<List<LightModuleDto>> GetModulesByCourseIdAsync(int courseId);
        Task<CourseDto?> GetCourseDetailsAsync(int id);
        Task<OperationResult> CreateAsync(CreateEditCourseDto input);
        Task<OperationResult> EditAsync(CreateEditCourseDto input);
        Task<OperationResult> DeleteAsync(int id);
    }
}
