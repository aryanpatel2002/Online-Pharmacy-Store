using PharmacyAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyAPI.Repositories.Interfaces
{
    public interface IPrescriptionRepository
    {
        Task<Prescription?> GetByIdAsync(int id);
        Task<IEnumerable<Prescription>> GetAllAsync();
        Task<IEnumerable<Prescription>> GetByUserIdAsync(int userId);
        Task AddAsync(Prescription prescription);
        Task UpdateAsync(Prescription prescription);
    }
}
