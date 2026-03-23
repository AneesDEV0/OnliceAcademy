using Data.Enums;
using Infrastructre.Dtos.Course;

namespace Infrastructre.Dtos.Subscriptions
{
    public class LightSubscriptionDto
    {
        public int Id { get; set; }

        public int StudentProfileId { get; set; }

        public LightCourseDto Course { get; set; }

        public DateTime? ActivateSubscriptionDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public SubscriptionStatus SubscriptionStatus { get; set; }

        public DateTime? DateCreated { get; set; }
        
    }
}
