using Microsoft.AspNetCore.Http;

namespace Infrastructre.Services.FileService
{
    public interface IFileService
    {
        public Task<string> SaveFileAsync(IFormFile file, string subfolderPath, string? id = null);

        public bool DeleteFile(string relativePath);
    }
}
