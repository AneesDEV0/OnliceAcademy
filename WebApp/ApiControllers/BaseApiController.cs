using Infrastructre.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace WebApp.ApiControllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    [Produces("application/json")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ApiExplorerSettings(GroupName = "v1")]
    public class BaseApiController : ControllerBase
    {
        protected IActionResult ApiResult<T>(Result<T> result)
        {
            if (result.Succeeded)
            {
                return StatusCode(result.StatusCode, ApiResponse<T>.SuccessResponse(result.Data!));
            }

            return StatusCode(result.StatusCode, ApiResponse<T>.FailResponse(result.Errors));
        }

        protected Result<object> CheckFileIsValidImage(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return Result<object>.Fail("File is empty.", (int)HttpStatusCode.BadRequest);

            var allowedExtensions = new[] {
                ".jpg", ".jpeg", ".png", ".gif", ".webp",
                ".bmp", ".tiff", ".tif", ".heic", ".heif"
            };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return Result<object>
                    .Fail("Invalid image file extension.",
                    (int)HttpStatusCode.BadRequest);

            return Result<object>.Success(new { }); // Success without payload
        }

    }
}
