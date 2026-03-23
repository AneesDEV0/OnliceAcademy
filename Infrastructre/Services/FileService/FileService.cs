
using Microsoft.AspNetCore.Http;

namespace Infrastructre.Services.FileService
{
    public class FileService : IFileService
    {
        private readonly string _contentRootPath;

        public FileService(string contentRootPath)
        {
            _contentRootPath = contentRootPath;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string subfolderPath, string? id = null)
        {
            var uploadsPath = Path.Combine(_contentRootPath, "uploads", subfolderPath);
            Directory.CreateDirectory(uploadsPath);

            string fileName;

            if (id != null)
            {
                fileName = $"{id}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            }
            else
            {
                fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            }

            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = $"/uploads/{subfolderPath}/{fileName}";

            return relativePath;
        }

        public bool DeleteFile(string relativePath)
        {
            var fullPath = Path.Combine(_contentRootPath,
                relativePath.TrimStart('/')
                .Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }

            return false;
        }
    }
}
