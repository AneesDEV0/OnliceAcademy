using Infrastructre.Services.ApiServices.PlatformInfoService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers
{
    [Route("api/[controller]/[action]")]
    public class PlatformInfoController : BaseApiController
    {
        private readonly IPlatformInfoService _platformInfoService;
        
        public PlatformInfoController(IPlatformInfoService platformInfoService)
        {
            _platformInfoService = platformInfoService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetPlatformInfo()
        {
            var result = await _platformInfoService.GetPlatformInfoAsync();
            
            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetWhatsAppSupportInfo()
        {
            var result = await _platformInfoService.GetWhatsAppSupportAsync();

            return ApiResult(result);
        }
    }
}
