using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Models;
using PharmacyAPI.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace PharmacyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly PharmacyContext _context;
        private readonly IJwtService _jwtService;

        public AuthController(PharmacyContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody]RegisterRequest user)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                    return BadRequest("Email already exists");

                var usr = new User
                {
                    UserName = user.UserName,
                    Email = user.Email,
                    PasswordHash = HashPassword(user.Password),
                    Role = user.Role ?? "Customer"
                };
                
                _context.Users.Add(usr);
                await _context.SaveChangesAsync();

                return Ok(new { message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred during registration");
            }
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new { message = "Backend is running", timestamp = DateTime.UtcNow });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                Console.WriteLine($"Login attempt for: {request.Email}");
                
                if (!ModelState.IsValid)
                {
                    Console.WriteLine("Model state invalid");
                    return BadRequest(ModelState);
                }

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (user == null)
                {
                    Console.WriteLine($"User not found: {request.Email}");
                    return Unauthorized("Invalid credentials");
                }
                
                if (!VerifyPassword(request.Password, user.PasswordHash))
                {
                    Console.WriteLine("Password verification failed");
                    return Unauthorized("Invalid credentials");
                }

                var token = _jwtService.GenerateToken(user);
                var response = new { token, id = user.Id, userName = user.UserName, email = user.Email, role = user.Role };
                Console.WriteLine($"Login successful for: {user.Email}, Role: {user.Role}");
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login error: {ex.Message}");
                return StatusCode(500, "An error occurred during login");
            }
        }

        private string HashPassword(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[16];
            rng.GetBytes(salt);
            
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(32);
            
            var combined = new byte[48];
            Array.Copy(salt, 0, combined, 0, 16);
            Array.Copy(hash, 0, combined, 16, 32);
            
            return Convert.ToBase64String(combined);
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            try
            {
                var combined = Convert.FromBase64String(storedHash);
                var salt = new byte[16];
                var hash = new byte[32];
                
                Array.Copy(combined, 0, salt, 0, 16);
                Array.Copy(combined, 16, hash, 0, 32);
                
                using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
                var testHash = pbkdf2.GetBytes(32);
                
                return hash.SequenceEqual(testHash);
            }
            catch
            {
                return false;
            }
        }
    }


}
