using PharmacyAPI.Models;
using PharmacyAPI.Repositories.Interfaces;
using PharmacyAPI.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PharmacyAPI.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        public AuthService(IUserRepository userRepo) => _userRepo = userRepo;

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            var user = await _userRepo.GetByEmailAsync(email);
            if (user == null) return null;
            if (VerifyPassword(password, user.PasswordHash)) return user;
            return null;
        }

        public async Task RegisterAsync(User user, string password)
        {
            user.PasswordHash = HashPassword(password);
            await _userRepo.AddAsync(user);
        }
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private bool VerifyPassword(string password, string hash) =>
            HashPassword(password) == hash;
    }
}
