using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace PharmacyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly PharmacyContext _context;

        public AdminController(PharmacyContext context)
        {
            _context = context;
        }

        [HttpGet("pending-prescriptions")]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<IActionResult> GetPendingPrescriptions([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var pending = await _context.Prescriptions
                    .Where(p => p.Status == "Pending")
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
                    
                return Ok(pending);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving prescriptions");
            }
        }

        [HttpPut("verify/{id}")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<IActionResult> VerifyPrescription(int id, [FromBody] VerifyPrescriptionDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var prescription = await _context.Prescriptions.FindAsync(id);
                if (prescription == null) 
                    return NotFound("Prescription not found");

                var validStatuses = new[] { "Approved", "Rejected", "Pending" };
                if (!validStatuses.Contains(dto.Status))
                    return BadRequest("Invalid status");

                prescription.Status = dto.Status;
                prescription.VerifiedBy = User.Identity?.Name ?? "System";
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Prescription {dto.Status}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while verifying prescription");
            }
        }
    }
}
