
using Data.Models.IdentityModels;

namespace Data.Models
{
    public class StudentProfile : BaseModel
    {
        public int ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public UserDevice? UserDevice { get; set; }

        public ICollection<Location> Locations { get; set; }

        public string? SchoolName { get; set; }

        public string? SchoolAddress { get; set; }

        public DateTime? BirthDate { get; set; }

        public int? CityId { get; set; }
        public City? City { get; set; }

        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
        
        public ICollection<AppNotification> AppNotifications { get; set; } = new List<AppNotification>();
        public ICollection<CourseReview> CourseReviews { get; set; } = new List<CourseReview>();
    }
}
