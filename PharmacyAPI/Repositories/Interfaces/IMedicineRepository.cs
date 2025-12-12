using PharmacyAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyAPI.Repositories.Interfaces
{
    public interface IMedicineRepository
    {
        Task<Medicine?> GetByIdAsync(int id);
        Task<IEnumerable<Medicine>> GetAllAsync();
        Task AddAsync(Medicine medicine);
        Task UpdateAsync(Medicine medicine);
        Task DeleteAsync(Medicine medicine);
    }
}
