using PharmacyAPI.Models;
using PharmacyAPI.Repositories.Interfaces;
using PharmacyAPI.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyAPI.Services.Implementations
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _repo;
        public MedicineService(IMedicineRepository repo) => _repo = repo;

        public async Task<Medicine> CreateAsync(Medicine medicine)
        {
            await _repo.AddAsync(medicine);
            return medicine;
        }

        public async Task DeleteAsync(int id)
        {
            var m = await _repo.GetByIdAsync(id);
            if (m == null) return;
            await _repo.DeleteAsync(m);
        }

        public async Task<IEnumerable<Medicine>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Medicine?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task UpdateAsync(Medicine medicine) => await _repo.UpdateAsync(medicine);
    }
}
