using PharmacyAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyAPI.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(Order order);
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetByUserAsync(int userId);
        Task UpdateAsync(Order order);
    }
}
