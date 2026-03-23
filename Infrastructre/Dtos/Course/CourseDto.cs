using Data.Enums;
using Infrastructre.Dtos.Categories;
using Infrastructre.Dtos.GeneralMvcDto;
using Infrastructre.Dtos.Module;

namespace Infrastructre.Dtos.Course
{
    public class CourseDto : SearchDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public string? CoursePhotoPath { get; set; }

        public string TeacherName { get; set; }

        public string? TeacherPhotoPath { get; set; }

        public decimal Price { get; set; }

        public SubscriptionStatus? SubscriptionStatus { get; set; }

        public int DurationInMonths { get; set; }

        public string? WhatsAppLink { get; set; }

        public int VideoCount { get; set; }
        public int ExamCount { get; set; }

        public int? CompletionPercentage { get; set; }

        public int? CategoryId { get; set; }
        public LightCategoryDto Category { get; set; }

        public DateTime DateCreated { get; set; }

        public IEnumerable<ModuleDto>? Modules { get; set; }
        public bool IsPaymentEnabled { get; set; }
    }
}
