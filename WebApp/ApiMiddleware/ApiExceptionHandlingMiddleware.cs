using Infrastructure.ApiResources;
using System.Net;

namespace WebApp.ApiMiddleware
{
    public class ApiExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiExceptionHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        public ApiExceptionHandlingMiddleware(RequestDelegate next,
            ILogger<ApiExceptionHandlingMiddleware> logger,
            IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task Invoke(HttpContext context)
        {
            // Skip non-API requests (e.g., Razor views)
            if (!context.Request.Path.StartsWithSegments("/api"))
            {
                await _next(context);
                return;
            }

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred");

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var errorResponse = new
                {
                    success = false,
                    errors = new[] {
                    _env.IsDevelopment()
                        ? ex.Message // For dev, include message only
                        : ApiResources.UnexpectedError
                },
                    message = _env.IsDevelopment() ? ex.Message : ApiResources.InternalServerError
                };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
        }
    }

}
