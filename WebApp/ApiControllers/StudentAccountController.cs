using Infrastructre.Dtos.Files;
using Infrastructre.Dtos.Location;
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Services.ApiServices.LocationService;
using Infrastructre.Services.ApiServices.StudentAccountService;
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
    public class StudentAccountController : BaseApiController
    {
        private readonly IStudentAccountService _studentAccountService;
        private readonly ILocationService _locationService;

        public StudentAccountController(
            IStudentAccountService studentAccountService,
            ILocationService locationService)
        {
            _studentAccountService = studentAccountService;
            _locationService = locationService;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public async Task<IActionResult> GetStudentAccount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            var result = await _studentAccountService.GetStudentAccountByUserIdAsync(userId);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPut]
        public async Task<IActionResult> UpdateStudentProfile([FromBody] UpdateStudentProfileDto updateProfileDto)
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

            var result = await _studentAccountService.UpdateStudentProfileAsync(updateProfileDto, userId);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadProfilePhoto([FromForm] UploadFileRequest request)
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

            var result = await _studentAccountService
                .UpdateProfilePhotoAsync(userId, file);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPut]
        public async Task<IActionResult> UpdateStudentLocation([FromBody] UpdateLocationRequestDto locationRequestDto)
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

            var result = await _locationService.AddNewLocationAsync(locationRequestDto, userId);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpDelete]
        public async Task<IActionResult> DeleteStudentAccount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            var result = await _studentAccountService.DeleteAccountAsync(userId);

            return ApiResult(result);
        }
    }
}
