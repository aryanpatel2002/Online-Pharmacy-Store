using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using PharmacyAPI.Services.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace PharmacyAPI.Services.Implementations
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        public FileService(IWebHostEnvironment env) => _env = env;

        public async Task DeleteFileAsync(string relativePath)
        {
            try
            {
                if (string.IsNullOrEmpty(relativePath)) return;
                
                // Sanitize path to prevent traversal
                var sanitized = SanitizePath(relativePath);
                if (string.IsNullOrEmpty(sanitized)) return;
                
                var webRoot = _env.WebRootPath ?? "wwwroot";
                var fullPath = Path.Combine(webRoot, sanitized);
                
                // Ensure the path is within webroot
                var normalizedPath = Path.GetFullPath(fullPath);
                var normalizedWebRoot = Path.GetFullPath(webRoot);
                
                if (!normalizedPath.StartsWith(normalizedWebRoot))
                    throw new UnauthorizedAccessException("Path traversal detected");
                
                if (File.Exists(normalizedPath)) 
                    File.Delete(normalizedPath);
            }
            catch (Exception ex)
            {
                // Log error but don't expose details
                throw new InvalidOperationException("File deletion failed");
            }
        }

        public async Task<string> SavePrescriptionAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    throw new ArgumentException("Invalid file");
                
                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(extension))
                    throw new ArgumentException("Invalid file type");
                
                // Validate file size (5MB max)
                if (file.Length > 5 * 1024 * 1024)
                    throw new ArgumentException("File too large");
                
                var webRoot = _env.WebRootPath ?? "wwwroot";
                var uploads = Path.Combine(webRoot, "uploads");
                if (!Directory.Exists(uploads)) 
                    Directory.CreateDirectory(uploads);

                var fileName = $"{Guid.NewGuid()}{extension}";
                var path = Path.Combine(uploads, fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await file.CopyToAsync(stream);

                return $"/uploads/{fileName}";
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("File save failed");
            }
        }
        
        private string SanitizePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return string.Empty;
            
            // Remove dangerous characters and patterns
            path = path.Replace("..", "").Replace("~", "");
            path = Regex.Replace(path, @"[<>:""\|?*]", "");
            
            return path.TrimStart('/', '\\');
        }
    }
}
