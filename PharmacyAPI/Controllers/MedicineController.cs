using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Models;

namespace PharmacyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicineController : ControllerBase
    {
        private readonly PharmacyContext _context;

        public MedicineController(PharmacyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var medicines = await _context.Medicines.ToListAsync();
            return Ok(medicines);
        }

        [HttpPost]
        public async Task<IActionResult> AddMedicine([FromBody] MedicineDto dto)
        {
            var medicine = new Medicine
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                RequiresPrescription = dto.RequiresPrescription
            };

            _context.Medicines.Add(medicine);
            await _context.SaveChangesAsync();

            return Ok(medicine);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var med = await _context.Medicines.FindAsync(id);
            if (med == null) return NotFound();

            _context.Medicines.Remove(med);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Deleted successfully" });
        }
    }
}
