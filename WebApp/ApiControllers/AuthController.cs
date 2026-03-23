using Infrastructre.Dtos.Auth;
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Services.ApiServices.ApiPlacesService;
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
    public class AuthController : BaseApiController
    {
        private readonly IStudentAccountService _studentAccountService;
        private readonly IApiPlacesService _apiPlacesService;

        public AuthController(IStudentAccountService studentAccountService,
            IApiPlacesService apiPlacesService)
        {
            _studentAccountService = studentAccountService;
            _apiPlacesService = apiPlacesService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetCountries()
        {
            var result = await _apiPlacesService.GetCountriesAsync();

            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpGet("{countryId?}")]
        public async Task<IActionResult> GetCities([FromRoute] int? countryId)
        {
            var result = await _apiPlacesService.GetCitiesAsync(countryId);

            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> RegisterStudent(
            [FromBody] RegisterStudentDto registerStudentDto)
        {
            if (!ModelState.IsValid)
            {
                var badResult = Result<object>
                    .Fail(ModelState.ToErrorMessage(), (int)HttpStatusCode.BadRequest);

                return ApiResult(badResult);
            }

            var result = await _studentAccountService.RegisterStudentAsync(registerStudentDto);

            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> SendOtpToVerifyPhone([FromBody] SendOtpRequestDto sendOtpRequestDto)
        {
            if (!ModelState.IsValid)
            {
                var badResult = Result<object>
                    .Fail(ModelState.ToErrorMessage(), (int)HttpStatusCode.BadRequest);

                return ApiResult(badResult);
            }

            var result = await _studentAccountService.SendOtpToVerifyPhoneAsync(sendOtpRequestDto);

            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ForgotPassword([FromBody] SendOtpRequestDto sendOtpRequestDto)
        {
            if (!ModelState.IsValid)
            {
                var badResult = Result<object>
                    .Fail(ModelState.ToErrorMessage(), (int)HttpStatusCode.BadRequest);

                return ApiResult(badResult);
            }

            var result = await _studentAccountService.ForgotPasswordAsync(sendOtpRequestDto);

            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> VerifyOtpRequest([FromBody] VerifyOtpRequestDto verifyOtpRequestDto)
        {
            if (!ModelState.IsValid)
            {
                var badResult = Result<object>
                    .Fail(ModelState.ToErrorMessage(), (int)HttpStatusCode.BadRequest);

                return ApiResult(badResult);
            }

            var result = await _studentAccountService.VerifyOtpRequestAsync(verifyOtpRequestDto);

            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto resetPasswordDto)
        {
            if (!ModelState.IsValid)
            {
                var badResult = Result<object>
                    .Fail(ModelState.ToErrorMessage(), (int)HttpStatusCode.BadRequest);

                return ApiResult(badResult);
            }

            var result = await _studentAccountService
                .ResetPasswordAsync(resetPasswordDto);

            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> LoginStudent([FromBody] LoginStudentDto dto)
        {
            if (!ModelState.IsValid)
            {
                var badResult = Result<object>
                    .Fail(ModelState.ToErrorMessage(), (int)HttpStatusCode.BadRequest);

                return ApiResult(badResult);
            }

            var result = await _studentAccountService.LoginStudentAsync(dto);

            return ApiResult(result);
        }
        
        [AllowAnonymous] // Access token is expired at this time
        [HttpPost]
        public async Task<IActionResult> RefreshAccessToken([FromBody] TokenRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                var badResult = Result<object>
                    .Fail(ModelState.ToErrorMessage(), (int)HttpStatusCode.BadRequest);

                return ApiResult(badResult);
            }

            var result = await _studentAccountService.RefreshAccessTokenAsync(dto);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpDelete]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var badResult = Result<object>
                    .Fail(ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                return ApiResult(badResult);
            }

            var result = await _studentAccountService.LogoutAsync(userId);

            return ApiResult(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPut]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto changePasswordDto)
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

            var result = await _studentAccountService
                .ChangePasswordAsync(userId, changePasswordDto);

            return ApiResult(result);
        }
    }
}
