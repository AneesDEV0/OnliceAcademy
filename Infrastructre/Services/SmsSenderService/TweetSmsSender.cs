using Infrastructre.Helpers;
using Infrastructre.Settings;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Infrastructre.Services.SmsSenderService
{
    public class TweetSmsSender : ISmsSenderService
    {
        private readonly TweetSmsSettings _settings;
        private readonly HttpClient _httpClient;

        public TweetSmsSender(IOptions<TweetSmsSettings> settings)
        {
            _settings = settings.Value;

            _httpClient = new HttpClient();

            _httpClient.DefaultRequestHeaders
                .Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task SendSmsAsync(string toPhoneNumber, string message)
        {
            var localNumber = PhoneNumberHelper.ToLocalPalestinianFormat(toPhoneNumber);

            if (localNumber == null)
                throw new Exception("Phone number is not allowed.");

            var requestBody = new
            {
                api_key = _settings.ApiKey,
                sender = _settings.Sender,
                message,
                to = localNumber,
                groups = "",
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(_settings.ApiUrl, content);

            var responseContent = await response.Content.ReadAsStringAsync();

            try
            {
                var result = JsonSerializer.Deserialize<TweetSmsResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (result is null || result.Code != 999)
                {
                    var errorMsg = result?.Msg ?? "Unknown error from TweetSMS";
                    throw new Exception($"TweetSMS failed: Code={result?.Code}, Message={errorMsg}");
                }
            }
            catch (JsonException)
            {
                throw new Exception("Failed to parse TweetSMS API response: " + responseContent);
            }
        }
    }

    public class TweetSmsResponse
    {
        public string Status { get; set; }
        public int Code { get; set; }
        public string Msg { get; set; }
    }
}
