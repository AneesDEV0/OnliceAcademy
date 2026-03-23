using Data.Enums;

namespace Data.Models
{
    public class Course : BaseModel
    {
        public string Name { get; set; }

        public string? Description { get; set; } = string.Empty;

        public string? CoursePhotoPath { get; set; }

        public int? TeacherProfileId { get; set; }
        public TeacherProfile? TeacherProfile { get; set; }

        public decimal Price { get; set; }

        public int DurationInMonths { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<Module> Modules { get; set; }

        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
        public ICollection<CourseReview> Reviews { get; set; } = new List<CourseReview>();

    }
}
    