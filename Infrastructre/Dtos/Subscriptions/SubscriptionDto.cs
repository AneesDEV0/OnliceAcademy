using Data.Enums;
using Infrastructre.Dtos.GeneralMvcDto;
using Infrastructre.Dtos.Payments;
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Dtos.Course;

namespace Infrastructre.Dtos.Subscriptions
{
    public class SubscriptionDto : SearchDto
    {
        public int Id { get; set; }

        public int? StudentProfileId { get; set; }
        public StudentProfileDto? StudentProfile { get; set; }

        public int? CourseId { get; set; }
        public CourseDto? Course { get; set; }

        public DateTime? ActivateSubscriptionDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public SubscriptionStatus? SubscriptionStatus { get; set; }

        public DateTime? DateCreated { get; set; }
        
        public IEnumerable<PaymentDto> Payments { get; set; }
        public PaymentMethod? MainPaymentMethod { get; set; }
        public PaymentStatus? MainPaymentStatus { get; set; }

    }
}
