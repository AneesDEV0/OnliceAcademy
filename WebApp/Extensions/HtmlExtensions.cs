using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Extensions
{
    public static class HtmlExtensions
    {
        public static string IsActive(this IHtmlHelper html, string controller = null, string action = null)
        {
            var routeData = html.ViewContext.RouteData;

            var routeAction = routeData.Values["action"]?.ToString();
            var routeController = routeData.Values["controller"]?.ToString();

            var isActive = true;

            if (!string.IsNullOrEmpty(controller))
                isActive &= string.Equals(controller, routeController, StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(action))
                isActive &= string.Equals(action, routeAction, StringComparison.OrdinalIgnoreCase);

            return isActive ? "active" : "";
        }

        public static string IsMenuOpen(this IHtmlHelper html, params string[] controllers)
        {
            var routeController = html.ViewContext.RouteData.Values["controller"]?.ToString();

            return controllers.Any(c => string.Equals(c, routeController, StringComparison.OrdinalIgnoreCase)) ? "show" : "";
        }
    }
}
