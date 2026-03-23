
using Infrastructre.Dtos.PlatformInfo;

namespace Infrastructre.Services.MvcServices.PlatformInfoService
{
    public interface IPlatformInfoService
    {
        public Task<PlatformInfoDto> GetPlatformInfoAsync();

        public Task<OperationResult> UpdateTermsAndConditionsAsync(string input);
        
        public Task<OperationResult> UpdateAboutUsAsync(string input);
        
        public Task<OperationResult> UpdateContactUsAsync(string input);

        public Task<OperationResult> UpdateWhatsAppSupportAsync(string input);

        public Task<OperationResult> UpdateFacebookLinkAsync(string input);

        public Task<OperationResult> UpdateInstagramLinkAsync(string input);

        public Task<OperationResult> UpdateTelegramLinkAsync(string input);

        public Task<OperationResult> UpdateYouTubeChannelLinkAsync(string input);
    }
}
