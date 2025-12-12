using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using PharmacyAPI.Data;
using PharmacyAPI.Models;
using PharmacyAPI.Services.Interfaces;

namespace PharmacyAPI.Services.Implementations
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly PharmacyContext _context;
        private readonly IWebHostEnvironment _env;

        public PrescriptionService(PharmacyContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<string> UploadPrescription(int userId, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    throw new ArgumentException("Invalid file");

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(extension))
                    throw new ArgumentException("Only image and PDF files are allowed");

                if (file.Length > 10 * 1024 * 1024)
                    throw new ArgumentException("File size cannot exceed 10MB");

                var allowedContentTypes = new[] { "image/jpeg", "image/png", "application/pdf" };
                if (!allowedContentTypes.Contains(file.ContentType))
                    throw new ArgumentException("Invalid file content type");

                var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var folderPath = Path.Combine(webRoot, "prescriptions");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = file.FileName;
                var filePath = Path.Combine(folderPath, fileName);

                var normalizedPath = Path.GetFullPath(filePath);
                var normalizedFolder = Path.GetFullPath(folderPath);
                if (!normalizedPath.StartsWith(normalizedFolder))
                    throw new UnauthorizedAccessException("Invalid file path");

                using (var stream = new FileStream(normalizedPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var prescription = new Prescription
                {
                    FilePath = $"prescriptions/{fileName}",
                    OriginalFileName = file.FileName,
                    UserId = userId,
                    Status = "Pending",
                    UploadedAt = DateTime.UtcNow
                };

                _context.Prescriptions.Add(prescription);
                await _context.SaveChangesAsync();

                return "Prescription uploaded successfully";
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to upload prescription");
            }
        }
    }
}
