using PharmacyAPI.Models;
using PharmacyAPI.Repositories.Interfaces;
using PharmacyAPI.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyAPI.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        public OrderService(IOrderRepository orderRepo) => _orderRepo = orderRepo;

        public async Task<Order> CreateOrderAsync(Order order)
        {
            await _orderRepo.AddAsync(order);
            return order;
        }

        public async Task<Order?> GetByIdAsync(int id) => await _orderRepo.GetByIdAsync(id);

        public async Task<IEnumerable<Order>> GetByUserAsync(int userId) => await _orderRepo.GetByUserIdAsync(userId);

        public async Task UpdateAsync(Order order) => await _orderRepo.UpdateAsync(order);
    }
}
