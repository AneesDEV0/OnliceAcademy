
using Data.Enums;

namespace Infrastructre.Dtos.Course
{
    public class LightCourseDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public string? CoursePhotoPath { get; set; }

        public string TeacherName { get; set; }

        public string? TeacherPhotoPath { get; set; }

        public decimal Price { get; set; }

        public string? WhatsAppLink { get; set; }

        public bool HasActiveSubscription { get; set; }

        public int VideoCount { get; set; } = 0;
        public int ExamCount { get; set; } = 0;

        public int? CompletionPercentage { get; set; }
    }
}
