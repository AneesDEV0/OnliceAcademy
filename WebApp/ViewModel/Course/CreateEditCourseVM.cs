using Infrastructre.Dtos.Categories;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Module;

namespace WebApp.ViewModel.Course
{
    public class CreateEditCourseVM
    {
        public CreateEditCourseDto Course { get; set; }
        public List<CategoryDto> Categories { get; set; }
        public List<LightModuleDto> Modules { get; set; }
    }
}
