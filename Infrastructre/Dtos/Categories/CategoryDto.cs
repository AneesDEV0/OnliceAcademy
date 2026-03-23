using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.GeneralMvcDto;

namespace Infrastructre.Dtos.Categories
{
    public class CategoryDto : SearchDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Order { get; set; }
        public bool? IsActive { get; set; }

        public IEnumerable<LightCourseDto>? Courses { get; set; }
    }
}
