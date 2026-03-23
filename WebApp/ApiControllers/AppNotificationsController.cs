using Infrastructre.Services.NotificationService;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

namespace WebApp.ApiControllers
{
    [Route("api/[controller]/[action]")]
    public class AppNotificationsController : BaseApiController
    {
        private readonly INotificationService _notificationService;

        public AppNotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public async Task<IActionResult> GetNotifications([FromQuery] int? skipCount, [FromQuery] int? limitCount)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            var result = await _notificationService
                .GetStudentAppNotificationsAsync(userId, skipCount, limitCount);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPut("{id}")]
        public async Task<IActionResult> MarkAsRead([FromRoute] int id)
        {
            await _notificationService.MarkAsReadAsync(id);

            return Ok();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPut]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            await _notificationService.MarkAllAsReadAsync(userId);

            return Ok();
        }
    }
}
