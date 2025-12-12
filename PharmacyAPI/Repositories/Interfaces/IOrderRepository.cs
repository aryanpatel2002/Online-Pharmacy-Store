using PharmacyAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyAPI.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetByUserIdAsync(int userId);
        Task AddAsync(Order order);
        Task UpdateAsync(Order order);
    }
}
