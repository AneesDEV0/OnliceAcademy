
using Data.Enums;

namespace Data.Models
{
    public class Subscription : BaseModel
    {
        public int StudentProfileId { get; set; }
        public StudentProfile StudentProfile { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public DateTime? ActivateSubscriptionDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public SubscriptionStatus SubscriptionStatus { get; set; }
        
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
