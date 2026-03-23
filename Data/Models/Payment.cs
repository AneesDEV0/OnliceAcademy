
using Data.Enums;

namespace Data.Models
{
    public class Payment : BaseModel
    {
        public int SubscriptionId { get; set; }
        public Subscription Subscription { get; set; }

        public decimal Amount { get; set; }
        public string PaymentCurrency { get; set; }

        public DateTime? PaymentDate { get; set; }

        public PaymentMethod Method { get; set; } // e.g., Stripe, Lahza, BankTransfer
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        public string? GatewayTransactionId { get; set; }
        public string? GatewayReference { get; set; }
        public string? GatewayRedirectUrl { get; set; }

        public string? PaymentProofPath { get; set; } // For local bank uploads

        public string? Notes { get; set; }
    }
}
