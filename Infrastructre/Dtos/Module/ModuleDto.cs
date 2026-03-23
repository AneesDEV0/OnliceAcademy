using Infrastructre.Dtos.Content;
using Infrastructre.Dtos.GeneralMvcDto;
using Infrastructre.Dtos.Course;

namespace Infrastructre.Dtos.Module
{
    public class ModuleDto : SearchDto
    {
        public int Id { get; set; }
        public string ModuleTitle { get; set; }
        public int ModuleOrder { get; set; }
        public bool? IsActive { get; set; }
        public int CourseId { get; set; }
        public LightCourseDto? Course { get; set; }

        public DateTime DateCreated { get; set; }

        public IEnumerable<ContentDto>? Contents { get; set; }
    }
}
