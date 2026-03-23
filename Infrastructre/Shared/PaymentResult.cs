
using Data.Enums;

namespace Infrastructre.Shared
{
    public class PaymentResult
    {
        public bool Success { get; set; }

        public PaymentStatus PaymentStatus { get; set; }

        public string? Message { get; set; }

        public string? GatewayReference { get; set; }

        public string? GatewayRedirectUrl { get; set; }
    }
}
