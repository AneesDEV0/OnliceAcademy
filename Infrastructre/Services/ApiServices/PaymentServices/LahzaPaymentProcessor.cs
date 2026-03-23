using Data.Enums;
using Data.Models;
using Data.Models.IdentityModels;
using Infrastructre.Settings;
using Infrastructre.Shared;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Infrastructre.Services.ApiServices.PaymentServices
{
    public class LahzaPaymentProcessor : IPaymentProcessor
    {
        private readonly LahzaSettings _lahzaSettings;
        private readonly HttpClient _httpClient;

        public LahzaPaymentProcessor(IOptions<LahzaSettings> lahzaSettings)
        {
            _lahzaSettings = lahzaSettings.Value;

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://api.lahza.io/")
            };

            _httpClient.DefaultRequestHeaders
                .Authorization = 
                new AuthenticationHeaderValue("Bearer",
                _lahzaSettings.SecretKey);

            _httpClient.DefaultRequestHeaders
                .Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<PaymentResult> ProcessPaymentAsync(Course subject, ApplicationUser user)
        {
            try
            {
                // Build transaction reference with encoded metadata
                string transactionReference = $"sub-{subject.Id}-user-{user.Id}-{Guid.NewGuid().ToString().Substring(0, 8)}";

                // Prepare payload
                var payload = new
                {
                    amount = ((int)(subject.Price * 100)).ToString(), // amount in agorot
                    email = user.Email ?? "", // send empty string email
                    mobile = user.PhoneNumber, // phone number will be customer name in Lahza dashboard
                    currency = "ILS",
                    reference = transactionReference,
                    metadata = new
                    {
                        subject_id = subject.Id,
                        user_id = user.Id
                    }
                };

                string json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("transaction/initialize", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new PaymentResult
                    {
                        Success = false,
                        Message = $"Lahza error: {responseBody}",
                        PaymentStatus = PaymentStatus.Failed
                    };
                }

                using var doc = JsonDocument.Parse(responseBody);
                string? paymentLink = doc.RootElement.GetProperty("data").GetProperty("authorization_url").GetString();


                return new PaymentResult
                {
                    Success = true,
                    PaymentStatus = PaymentStatus.Processing,
                    Message = "Redirect to payment link",
                    GatewayReference = transactionReference,
                    GatewayRedirectUrl = paymentLink
                };
            }
            catch (Exception ex)
            {
                return new PaymentResult
                {
                    Success = false,
                    Message = $"Exception: {ex.Message}",
                    PaymentStatus = PaymentStatus.Failed
                };
            }
        }
    }
}
