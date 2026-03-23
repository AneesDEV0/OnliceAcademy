
namespace Data.Enums
{
    public enum PaymentStatus
    {
        Pending = 0,     // Default
        Processing = 1,  // Gateway charge created
        Paid = 2,        // Confirmed
        Failed = 3,      // Gateway failed
        Rejected = 4,    // Rejected by Admin
        AwaitingReview = 5 // Manual transfer proof uploaded, pending admin approval
    }
}
