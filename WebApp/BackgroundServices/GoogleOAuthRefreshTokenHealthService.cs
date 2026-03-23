using Data.DbContext;

namespace WebApp.BackgroundServices
{
    public class GoogleOAuthRefreshTokenHealthService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GoogleOAuthRefreshTokenHealthService> _logger;
        private readonly IConfiguration _config;
        private readonly TimeSpan _checkInterval = TimeSpan.FromDays(7); // Run weekly
        private readonly IOAuthRefreshTokenStatusService _statusService;

        public GoogleOAuthRefreshTokenHealthService(
            IServiceScopeFactory scopeFactory,
            ILogger<GoogleOAuthRefreshTokenHealthService> logger,
            IConfiguration config,
            IOAuthRefreshTokenStatusService statusService)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _config = config;
            _statusService = statusService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Checking refresh token health...");

                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    var isValid = await IsRefreshTokenStillValidAsync(dbContext);

                    _statusService.IsRefreshTokenValid = isValid;

                    if (!isValid)
                        _logger.LogWarning("Google refresh token is invalid or revoked. Admin action needed.");
                    else
                        _logger.LogInformation("Google refresh token is valid.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error checking Google refresh token health.");
                }

                await Task.Delay(_checkInterval, stoppingToken);
            }
        }

        private async Task<bool> IsRefreshTokenStillValidAsync(ApplicationDbContext dbContext)
        {
            var existingRefreshToken = await dbContext.GoogleAuthTokens.FindAsync(1);

            if (existingRefreshToken == null || string.IsNullOrWhiteSpace(existingRefreshToken.RefreshToken))
            {
                return false;
            }

            using var httpClient = new HttpClient();

            var requestData = new Dictionary<string, string?>
            {
                ["client_id"] = _config["GoogleOAuth:ClientId"],
                ["client_secret"] = _config["GoogleOAuth:ClientSecret"],
                ["refresh_token"] = existingRefreshToken.RefreshToken,
                ["grant_type"] = "refresh_token"
            };

            var response = await httpClient.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(requestData));

            if (response.IsSuccessStatusCode)
                return true;

            var body = await response.Content.ReadAsStringAsync();
            _logger.LogWarning($"Token refresh attempt failed: {body}");
            return false;
        }
    }
}
