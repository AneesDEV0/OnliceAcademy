using Data.Models;
using Data.Models.IdentityModels;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.PaymentServices
{
    public interface IPaymentProcessor
    {
        public Task<PaymentResult> ProcessPaymentAsync(Course subject, ApplicationUser user);
    }
}
