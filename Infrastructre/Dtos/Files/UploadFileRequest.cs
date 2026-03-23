
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.Files
{
    public class UploadFileRequest
    {
        [Required]
        public IFormFile File { get; set; }
    }
}
