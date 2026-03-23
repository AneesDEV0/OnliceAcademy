using Infrastructre.MvcResources;
using Infrastructre.Services.MvcServices.UploadVideosService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using WebApp.BackgroundServices;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]

    [ApiExplorerSettings(IgnoreApi = true)]
    public class UploadVideosController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IUploadVideosService _uploadVideosService;
        private readonly IOAuthRefreshTokenStatusService _statusService;

        public UploadVideosController(
            IConfiguration config,
            IUploadVideosService uploadVideosService,
            IOAuthRefreshTokenStatusService statusService)
        {
            _config = config;
            _uploadVideosService = uploadVideosService;
            _statusService = statusService;
        }

        [HttpGet("/oauth2callback")]
        public async Task<IActionResult> Callback(string? code, string? error)
        {
            if (!string.IsNullOrWhiteSpace(error))
                return BadRequest("Authorization failed: " + error);

            if (string.IsNullOrWhiteSpace(code))
                return BadRequest("Authorization code not set!");

            var result = await _uploadVideosService.ProcessOAuthCallback(code);

            switch (result)
            {
                case { Success: true }:
                    _statusService.IsRefreshTokenValid = true;
                    return RedirectToAction("Index", "Home");

                case { Success: false, Message: var message }:
                    return BadRequest(message);

                default:
                    return StatusCode(500, Global.ErrorOccured);
            }
        }

        [Authorize(Policy = Contents.AuthorizeYoutube)]
        [HttpGet]
        public IActionResult AuthorizeYoutube()
        {
            var url = QueryHelpers.AddQueryString(
                "https://accounts.google.com/o/oauth2/v2/auth?hl=ar",
                new Dictionary<string, string?>
                {
                    ["client_id"] = _config["GoogleOAuth:ClientId"],
                    ["redirect_uri"] = _config["GoogleOAuth:RedirectUri"],
                    ["response_type"] = "code",
                    ["scope"] = "https://www.googleapis.com/auth/youtube.upload",
                    ["access_type"] = "offline",
                    ["prompt"] = "consent"
                });

            return Redirect(url);
        }

        [Authorize(Policy = Contents.Create)]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadForm(
            [FromForm] IFormFile videoFile,
            [FromForm] string title,
            [FromForm] string description)
        {
            if (videoFile == null || videoFile.Length == 0)
                return BadRequest(Global.NoVideoFileUploaded);

            try
            {
                using var stream = videoFile.OpenReadStream();

                var uploadedVideoId = await _uploadVideosService.UploadVideoAsync(title, description, stream);

                return Ok(new { VideoId = uploadedVideoId, Message = Global.VideoUploadedSuccessfully });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{Global.ErrorUploadingVideo}: " + ex.Message);
            }
        }
    }
}
