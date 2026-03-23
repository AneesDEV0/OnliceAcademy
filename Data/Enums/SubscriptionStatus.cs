
namespace Data.Enums
{
    public enum SubscriptionStatus
    {
        PendingPayment = 0,  // Waiting for payment
        Active = 1,          // Payment approved, access granted
        Expired = 2,         // Subscription duration ended or manually deactivated
        Rejected = 3,         // Payment rejected or invalid
        Cancelled = 4,       // Manually cancelled
        Failed = 5           // Payment gateway failed
    }
}