using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.Models;
using PharmacyAPI.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PharmacyAPI.Repositories.Implementations
{
    public class PrescriptionRepository : IPrescriptionRepository
    {
        private readonly PharmacyContext _ctx;
        public PrescriptionRepository(PharmacyContext ctx) => _ctx = ctx;

        public async Task AddAsync(Prescription prescription)
        {
            await _ctx.Prescriptions.AddAsync(prescription);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<Prescription>> GetAllAsync() =>
            await _ctx.Prescriptions.Include(p => p.User).AsNoTracking().ToListAsync();

        public async Task<Prescription?> GetByIdAsync(int id) =>
            await _ctx.Prescriptions.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IEnumerable<Prescription>> GetByUserIdAsync(int userId) =>
            await _ctx.Prescriptions.Where(p => p.UserId == userId).AsNoTracking().ToListAsync();

        public async Task UpdateAsync(Prescription prescription)
        {
            _ctx.Prescriptions.Update(prescription);
            await _ctx.SaveChangesAsync();
        }
    }
}
