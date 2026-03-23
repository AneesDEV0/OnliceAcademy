using Microsoft.AspNetCore.Mvc;
using WebApp.BackgroundServices;

namespace WebApp.ViewComponents
{
    public class OAuthRefreshTokenStatusViewComponent : ViewComponent
    {
        private readonly IOAuthRefreshTokenStatusService _refreshTokenStatusService;

        public OAuthRefreshTokenStatusViewComponent(IOAuthRefreshTokenStatusService refreshTokenStatusService)
        {
            _refreshTokenStatusService = refreshTokenStatusService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            bool isValid = false;

            bool isStored = await _refreshTokenStatusService.CheckStoredRefreshTokenAsync();

            if (isStored)
            {
                isValid = _refreshTokenStatusService.IsRefreshTokenValid;
            }

            return View(isValid);
        }
    }
}
