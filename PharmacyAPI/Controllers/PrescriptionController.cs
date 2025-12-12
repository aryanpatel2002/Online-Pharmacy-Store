using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Services.Interfaces;

namespace PharmacyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PrescriptionController : ControllerBase
    {
        private readonly PharmacyContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IPrescriptionService _prescriptionService;

        public PrescriptionController(PharmacyContext context, IWebHostEnvironment env, IPrescriptionService prescriptionService)
        {
            _context = context;
            _env = env;
            _prescriptionService = prescriptionService;
        }

        [HttpPost("upload")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> UploadPrescription([FromForm] PrescriptionUploadDto dto)
        {
            if (dto.File == null)
                return BadRequest("No file uploaded.");

            var result = await _prescriptionService.UploadPrescription(dto.UserId, dto.File);
            return Ok(result);
        }

        [HttpPost("verify/{id}")]
        [Authorize(Roles = "Pharmacist, Admin")]
        public async Task<IActionResult> VerifyPrescription(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription == null)
                return NotFound("Prescription not found");

            prescription.Status = "Verified";
            await _context.SaveChangesAsync();

            return Ok(new { message = "Prescription verified successfully", prescription });
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Prescriptions.Include(p => p.User).ToListAsync();
            return Ok(data);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var data = await _context.Prescriptions
                .Where(p => p.UserId == userId)
                .ToListAsync();
            return Ok(data);
        }

        [HttpGet("file/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPrescriptionFile(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription == null)
                return NotFound("Prescription not found");

            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var filePath = Path.Combine(webRoot, prescription.FilePath);

            if (!System.IO.File.Exists(filePath))
                return NotFound("File not found");

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            var contentType = prescription.FilePath.EndsWith(".pdf") ? "application/pdf" : "image/jpeg";
            var fileName = prescription.OriginalFileName ?? Path.GetFileName(prescription.FilePath);

            return File(fileBytes, contentType, fileName);
        }
    }
}
