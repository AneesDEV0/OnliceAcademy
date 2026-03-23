using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Module;

namespace WebApp.ViewModel.Content
{
    public class IndexConstantVM
    {
        public List<CourseNameDto> Courses { get; set; }
        public List<LightModuleDto> Modules { get; set; }
    }
}
