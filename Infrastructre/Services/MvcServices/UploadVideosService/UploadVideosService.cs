using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2;
using Google.Apis.YouTube.v3;
using Microsoft.Extensions.Configuration;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Services;
using Microsoft.Extensions.Logging;
using Google.Apis.Upload;
using Google.Apis.YouTube.v3.Data;
using Data.DbContext;
using Data.Models;
using Infrastructre.MvcResources;

namespace Infrastructre.Services.MvcServices.UploadVideosService
{
    public class UploadVideosService : IUploadVideosService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IConfiguration _config;
        private readonly ILogger<UploadVideosService> _logger;

        public UploadVideosService(
            IConfiguration config,
            ILogger<UploadVideosService> logger,
            ApplicationDbContext dbContext)
        {
            _config = config;
            _logger = logger;
            _dbContext = dbContext;
        }

        public async Task<OperationResult> ProcessOAuthCallback(string code)
        {
            var result = new OperationResult();

            var clientSecrets = new ClientSecrets
            {
                ClientId = _config["GoogleOAuth:ClientId"],
                ClientSecret = _config["GoogleOAuth:ClientSecret"]
            };

            var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = clientSecrets,
                Scopes = [YouTubeService.Scope.YoutubeUpload]
            });

            try
            {
                var token = await flow.ExchangeCodeForTokenAsync(
                    "admin", code, _config["GoogleOAuth:RedirectUri"], CancellationToken.None);

                if (string.IsNullOrEmpty(token.RefreshToken))
                {
                    result.Success = false;
                    result.Message = "No refresh token received. Use 'prompt=consent' and 'access_type=offline'.";
                    
                }

                await SaveOAuthRefreshTokenAsync(token.RefreshToken);

                result.Success = true;
                result.Message = "Authorization successful. Refresh token saved.";    
            }
            catch (Exception e)
            {
                result.Success = false;
                result.Message = e.Message;
            }

            return result;
        }

        public async Task<string> UploadVideoAsync(string title, string description, Stream videoStream)
        {
            try
            {
                var refreshToken = await GetStoredOAuthRefreshTokenAsync();

                var token = new TokenResponse { RefreshToken = refreshToken };

                var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
                {
                    ClientSecrets = new ClientSecrets
                    {
                        ClientId = _config["GoogleOAuth:ClientId"],
                        ClientSecret = _config["GoogleOAuth:ClientSecret"]
                    }
                });

                var credential = new UserCredential(flow, "admin", token);
                var youtubeService = new YouTubeService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "Iqraa Academy"
                });

                var video = new Video
                {
                    Snippet = new VideoSnippet
                    {
                        Title = title,
                        Description = description,
                        CategoryId = "27", // Education
                        DefaultLanguage = "ar",
                        DefaultAudioLanguage = "ar"
                    },
                    Status = new VideoStatus
                    {
                        PrivacyStatus = "unlisted"
                    }
                };

                var videosInsertRequest = youtubeService.Videos.Insert(video, "snippet,status", videoStream, "video/*");

                videosInsertRequest.ProgressChanged += progress =>
                {
                    switch (progress.Status)
                    {
                        case UploadStatus.Uploading:
                            _logger.LogInformation($"Upload progress: {progress.BytesSent} bytes sent");
                            break;

                        case UploadStatus.Failed:
                            _logger.LogError(progress.Exception, "Upload failed");
                            break;

                        case UploadStatus.Completed:
                            _logger.LogInformation("Upload completed successfully");
                            break;
                    }
                };

                var uploadResult = await videosInsertRequest.UploadAsync();

                if (uploadResult.Status == UploadStatus.Completed)
                {
                    var uploadedVideoId = videosInsertRequest.ResponseBody?.Id;
                    _logger.LogInformation($"Video uploaded successfully with ID: {uploadedVideoId}");
                    return uploadedVideoId!;
                }
                else
                {
                    _logger.LogError($"Upload failed with status: {uploadResult.Status}");
                    throw new Exception(Global.ErrorOccured);
                }
            }
            catch (Google.GoogleApiException gEx) when (gEx.HttpStatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                // Token is likely invalid
                _logger.LogWarning("Access token is unauthorized. Clearing refresh token and marking as invalid.");

                await ClearStoredOAuthRefreshTokenAsync();

                throw new Exception(Global.VideoServiceIntegrationIssue, gEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading video to YouTube");
                throw;
            }
        }

        private async Task<string?> GetStoredOAuthRefreshTokenAsync()
        {
            var existingRefreshToken = await _dbContext.GoogleAuthTokens.FindAsync(1);

            return existingRefreshToken?.RefreshToken;
        }

        private async Task SaveOAuthRefreshTokenAsync(string refreshToken)
        {
            var existingRefreshToken = await _dbContext.GoogleAuthTokens.FindAsync(1);

            if (existingRefreshToken != null)
            {
                existingRefreshToken.RefreshToken = refreshToken;

                _dbContext.GoogleAuthTokens.Update(existingRefreshToken);
            }
            else
            {
                var newToken = new GoogleAuthToken
                {
                    Id = 1, // Fixed ID for simplicity
                    RefreshToken = refreshToken
                };

                await _dbContext.GoogleAuthTokens.AddAsync(newToken);
            }

            await _dbContext.SaveChangesAsync();
        }

        private async Task ClearStoredOAuthRefreshTokenAsync()
        {
            var tokenEntry = await _dbContext.GoogleAuthTokens.FindAsync(1);

            if (tokenEntry != null)
            {
                _dbContext.GoogleAuthTokens.Remove(tokenEntry);

                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
