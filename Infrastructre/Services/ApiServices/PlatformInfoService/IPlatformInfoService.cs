
using Infrastructre.Dtos.PlatformInfo;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.PlatformInfoService
{
    public interface IPlatformInfoService
    {
        public Task<Result<PlatformInfoDto>> GetPlatformInfoAsync();

        public Task<Result<string?>> GetWhatsAppSupportAsync();
    }
}
