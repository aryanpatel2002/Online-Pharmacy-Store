using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.Models;
using PharmacyAPI.Repositories.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyAPI.Repositories.Implementations
{
    public class MedicineRepository : IMedicineRepository
    {
        private readonly PharmacyContext _ctx;
        public MedicineRepository(PharmacyContext ctx) => _ctx = ctx;

        public async Task AddAsync(Medicine medicine)
        {
            await _ctx.Medicines.AddAsync(medicine);
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(Medicine medicine)
        {
            _ctx.Medicines.Remove(medicine);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<Medicine>> GetAllAsync() =>
            await _ctx.Medicines.AsNoTracking().ToListAsync();

        public async Task<Medicine?> GetByIdAsync(int id) =>
            await _ctx.Medicines.FindAsync(id);

        public async Task UpdateAsync(Medicine medicine)
        {
            _ctx.Medicines.Update(medicine);
            await _ctx.SaveChangesAsync();
        }
    }
}
