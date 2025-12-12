using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.Models;
using PharmacyAPI.Repositories.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace PharmacyAPI.Repositories.Implementations
{
    public class OrderRepository : IOrderRepository
    {
        private readonly PharmacyContext _ctx;
        public OrderRepository(PharmacyContext ctx) => _ctx = ctx;

        public async Task AddAsync(Order order)
        {
            await _ctx.Orders.AddAsync(order);
            await _ctx.SaveChangesAsync();
        }

        public async Task<Order?> GetByIdAsync(int id) =>
            await _ctx.Orders
                .Include(o => o.Items!)
                    .ThenInclude(oi => oi.Medicine)
                .Include(o => o.PrescriptionId)
                .FirstOrDefaultAsync(o => o.Id == id);

        public async Task<IEnumerable<Order>> GetByUserIdAsync(int userId) =>
            await _ctx.Orders
                .Include(o => o.Items!)
                    .ThenInclude(oi => oi.Medicine)
                .Where(o => o.UserId == userId)
                .AsNoTracking()
                .ToListAsync();

        public async Task UpdateAsync(Order order)
        {
            _ctx.Orders.Update(order);
            await _ctx.SaveChangesAsync();
        }
    }
}
