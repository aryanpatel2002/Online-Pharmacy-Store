using PharmacyAPI.Models;

namespace PharmacyAPI.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
