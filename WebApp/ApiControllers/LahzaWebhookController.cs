using Infrastructre.Services.ApiServices.SubscriptionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace WebApp.ApiControllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    [ApiController]
    [Route("api/webhooks/lahza")]
    public class LahzaWebhookController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly ILogger<LahzaWebhookController> _logger;

        public LahzaWebhookController(ISubscriptionService subscriptionService, ILogger<LahzaWebhookController> logger)
        {
            _subscriptionService = subscriptionService;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> HandleWebhook([FromBody] JsonElement body)
        {
            try
            {
                _logger.LogInformation("Received Lahza Webhook: {Body}", body.ToString());

                // Validate top-level structure
                if (!body.TryGetProperty("event", out var eventProp) ||
                    eventProp.GetString() != "charge.success")
                {
                    _logger.LogWarning("Ignoring non-success event.");
                    return Ok();
                }

                if (!body.TryGetProperty("data", out var data))
                {
                    _logger.LogError("Missing 'data' property in webhook.");
                    return BadRequest("Missing data");
                }

                string? status = data.GetProperty("status").GetString();
                if (status != "success")
                {
                    _logger.LogWarning("Payment not successful. Status: {Status}", status);
                    return Ok(); // Acknowledge to prevent retries
                }

                string? reference = data.GetProperty("reference").GetString();

                // Extract metadata
                if (!data.TryGetProperty("metadata", out var metadata))
                {
                    _logger.LogError("Missing metadata in webhook.");
                    return BadRequest("Missing metadata");
                }

                int subjectId = metadata.GetProperty("subject_id").GetInt32();
                string userId = metadata.GetProperty("user_id").ToString(); // Assuming it's string

                _logger.LogInformation("Webhook confirms payment for user {UserId}, subject {SubjectId}, reference {Reference}", userId, subjectId, reference);

                var result = await _subscriptionService
                    .ConfirmSuccessfulCardPaymentAsync(userId, subjectId, reference);

                if (!result.Succeeded)
                {
                    _logger.LogError("Failed to confirm subscription from webhook: {Errors}", result.Errors);
                }

                return Ok(); // Always return 200 to Lahza
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception during Lahza webhook processing.");
                return StatusCode(500);
            }
        }
    }
}