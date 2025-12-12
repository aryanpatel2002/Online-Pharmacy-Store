using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.Models;
using PharmacyAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace PharmacyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly PharmacyContext _context;

        public UserController(PharmacyContext context)
        {
            _context = context;
        }

        [HttpGet]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _context.Users
                    .Select(u => new UserDto
                    {
                        Id = u.Id,
                        Username = u.UserName,
                        Email = u.Email,
                        Role = u.Role
                    }).ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving users");
            }
        }

        [HttpPut("{id}/role")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _context.Users.FindAsync(id);
                if (user == null) 
                    return NotFound("User not found");

                var validRoles = new[] { "Admin", "Pharmacist", "Customer" };
                if (!validRoles.Contains(dto.Role))
                    return BadRequest("Invalid role");

                user.Role = dto.Role;
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Role updated to {dto.Role}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while updating role");
            }
        }
    }
}
