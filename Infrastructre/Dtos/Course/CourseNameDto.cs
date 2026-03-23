using Data.Enums;

namespace Infrastructre.Dtos.Course
{
    public class CourseNameDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? CoursePhotoPath { get; set; }

        public string CategoryName { get; set; }
    }
}
