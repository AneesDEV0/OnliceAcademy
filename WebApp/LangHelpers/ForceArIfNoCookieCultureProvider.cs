using Microsoft.AspNetCore.Localization;

namespace WebApp.LangHelpers
{
    public class ForceArIfNoCookieCultureProvider : RequestCultureProvider
    {
        public override Task<ProviderCultureResult?> DetermineProviderCultureResult(HttpContext httpContext)
        {
            // Skip forcing "ar" for API requests
            var path = httpContext.Request.Path;
            if (path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult<ProviderCultureResult?>(null); // Let other providers (e.g., Accept-Language) handle it
            }

            var hasCultureCookie = httpContext.Request.Cookies.ContainsKey(CookieRequestCultureProvider.DefaultCookieName);

            if (!hasCultureCookie)
            {
                return Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult("ar", "ar"));
            }

            return Task.FromResult<ProviderCultureResult?>(null);
        }
    }
}
