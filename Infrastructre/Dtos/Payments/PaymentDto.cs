
using Data.Enums;
using Infrastructre.Dtos.Subscriptions;

namespace Infrastructre.Dtos.Payments
{
    public class PaymentDto
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }
        public string PaymentCurrency { get; set; }

        public DateTime? PaymentDate { get; set; }

        public PaymentMethod Method { get; set; }

        public PaymentStatus PaymentStatus { get; set; }
        public DateTime DateCreated { get; set; }

        public string? GatewayTransactionId { get; set; }
        public string? GatewayReference { get; set; }
        public string? GatewayRedirectUrl { get; set; }

        public string? PaymentProofPath { get; set; }

        public string? Notes { get; set; }
        public SubscriptionDto? Subscription { get; set; }

    }
}
