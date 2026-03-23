using Infrastructre.Dtos.Files;
using Infrastructre.Services.FileService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]

    [ApiExplorerSettings(IgnoreApi = true)]
    public class MvcFilesController : ControllerBase
    {
        private readonly IFileService _fileService;

        public MvcFilesController(IFileService fileService)
        {
            _fileService = fileService;
        }

        [Authorize]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadImage(
            [FromForm] ImageUploadTarget target,
            [FromForm] UploadFileRequest request,
            [FromForm] string? oldFilePath)
        {
            var file = request.File;

            if (file == null || file.Length == 0)
                return BadRequest("File is empty.");

            var allowedExtensions = new[] {
                ".jpg", ".jpeg", ".png", ".gif", ".webp",
                ".bmp", ".tiff", ".tif", ".heic", ".heif"
            };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return BadRequest("Invalid image file extension.");

            if (!ImageFolderMap.TryGetValue(target, out var subfolder))
                return BadRequest("Invalid upload target.");

            string relativePath = await _fileService.SaveFileAsync(file, subfolder);

            if (oldFilePath != null)
            {
                _fileService.DeleteFile(oldFilePath);
            }

            return Ok(new { success = true, relativePath });
        }

        [Authorize]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFile(
            [FromForm] FileUploadTarget target,
            [FromForm] UploadFileRequest request,
            [FromForm] string? oldFilePath)
        {
            var file = request.File;

            if (file == null || file.Length == 0)
                return BadRequest("File is empty.");

            if (!FileFolderMap.TryGetValue(target, out var subfolder))
                return BadRequest("Invalid upload target.");

            string relativePath = await _fileService.SaveFileAsync(file, subfolder);

            if (oldFilePath != null)
            {
                _fileService.DeleteFile(oldFilePath);
            }

            return Ok(new { success = true, relativePath });
        }

        private static readonly Dictionary<ImageUploadTarget, string> ImageFolderMap = new()
        {
            { ImageUploadTarget.UserProfilePhotos, "user_profile_photos" },
            { ImageUploadTarget.Banners, "banners" },
            { ImageUploadTarget.SubjectImages, "subject_images" },
            { ImageUploadTarget.TeacherImages, "teacher_images" },
            { ImageUploadTarget.PaymentProofs, "payments_proofs" }
        };

        private static readonly Dictionary<FileUploadTarget, string> FileFolderMap = new()
        {
            { FileUploadTarget.LectureFiles, "lecture_files" },
        };
    }

    public enum ImageUploadTarget
    {
        UserProfilePhotos = 0,
        Banners = 1,
        SubjectImages = 2,
        TeacherImages = 3,
        PaymentProofs = 4,
    }

    public enum FileUploadTarget
    {
        LectureFiles = 0,
    }
}
