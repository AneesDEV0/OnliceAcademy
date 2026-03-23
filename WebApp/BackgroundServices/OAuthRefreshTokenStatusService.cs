using Data.DbContext;

namespace WebApp.BackgroundServices
{
    public interface IOAuthRefreshTokenStatusService
    {
        bool IsRefreshTokenValid { get; set; }

        Task<bool> CheckStoredRefreshTokenAsync();
    }

    public class OAuthRefreshTokenStatusService : IOAuthRefreshTokenStatusService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public bool IsRefreshTokenValid { get; set; } = true;

        public OAuthRefreshTokenStatusService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task<bool> CheckStoredRefreshTokenAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var existingRefreshToken = await dbContext.GoogleAuthTokens.FindAsync(1);
            return !string.IsNullOrWhiteSpace(existingRefreshToken?.RefreshToken);
        }
    }
}
