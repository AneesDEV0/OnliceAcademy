using Infrastructre.Dtos.Files;
using Infrastructre.Services.ApiServices.BankAccountInfoService;
using Infrastructre.Services.ApiServices.CourseService;
using Infrastructre.Services.ApiServices.SubscriptionService;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;
using WebApp.Extensions;

namespace WebApp.ApiControllers
{
    [Route("api/[controller]/[action]")]
    public class SubscriptionsController : BaseApiController
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly ICourseService _courseService;
        private readonly IBankAccountInfoService _bankAccountInfoService;

        public SubscriptionsController(
            ISubscriptionService subscriptionService,
            ICourseService courseService,
            IBankAccountInfoService bankAccountInfoService)
        {
            _subscriptionService = subscriptionService;
            _courseService = courseService;
            _bankAccountInfoService = bankAccountInfoService;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost("{courseId}")]
        public async Task<IActionResult> PayWithCard([FromRoute] int courseId)
        {
            if (!ModelState.IsValid)
            {
                var badResult = Result<object>
                    .Fail(ModelState.ToErrorMessage(), (int)HttpStatusCode.BadRequest);

                return ApiResult(badResult);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            var result = await _subscriptionService
                .PayWithCardAsync(userId, courseId);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> PayWithUploadPaymentProof(
          [FromForm] int courseId, [FromForm] UploadFileRequest request)
        {
            var file = request.File;

            var fileCheck = CheckFileIsValidImage(file);

            if (!fileCheck.Succeeded)
                return ApiResult(fileCheck);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            var result = await _subscriptionService
                .PayWithUploadPaymentProofAsync(userId, courseId, file);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("{courseId}")]
        public async Task<IActionResult> CheckHasAccessToThisCourse([FromRoute] int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            var result = await _subscriptionService
                .CheckHasAccessToThisCourse(userId, courseId);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public async Task<IActionResult> GetStudentSubscriptions([FromQuery] string? searchKeyword)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            var result = await _subscriptionService
                .GetStudentSubscriptionsAsync(userId, searchKeyword);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("{id}")]
        public async Task<IActionResult> AuthGetCourse([FromRoute] int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            var result = await _courseService.GetByIdWithSubscriptionCheckAsync(id, userId);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost("{contentId}")]
        public async Task<IActionResult> MarkContentCompleted([FromRoute] int contentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            var result = await _subscriptionService
                .MarkContentAsCompletedAsync(userId, contentId);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public async Task<IActionResult> GetBankAccountInfo()
        {
            var result = await _bankAccountInfoService.GetBankAccountInfoAsync();

            return ApiResult(result);
        }
    }
}
