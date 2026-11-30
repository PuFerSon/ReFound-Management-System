using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace ReFound.Services
{
    public class ImageStorageService
    {
        private readonly IWebHostEnvironment _env;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        public ImageStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string? ValidateImage(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0) return null;

            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                return "Only .jpg, .jpeg, .png, and .webp image files are allowed.";
            }

            if (imageFile.Length > MaxFileSizeBytes)
            {
                return "Image size cannot exceed 5 MB.";
            }

            return null;
        }

        public async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            string ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            string uniqueFileName = $"{Guid.NewGuid()}{ext}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/uploads/{uniqueFileName}";
        }
    }
}