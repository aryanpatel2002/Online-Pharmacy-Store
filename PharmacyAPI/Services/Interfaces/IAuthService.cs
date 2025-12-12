using PharmacyAPI.Models;
using System.Threading.Tasks;

namespace PharmacyAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(User user, string password);
        Task<User?> AuthenticateAsync(string email, string password);
    }
}
