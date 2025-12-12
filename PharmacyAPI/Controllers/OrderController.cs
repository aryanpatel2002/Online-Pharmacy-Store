using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.Models;
using PharmacyAPI.DTOs;

namespace PharmacyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly PharmacyContext _context;

        public OrderController(PharmacyContext context)
        {
            _context = context;
        }

[HttpPost]
public async Task<IActionResult> CreateOrder([FromBody] OrderRequestDto orderRequest)
{
    if (orderRequest == null || orderRequest.Items == null || !orderRequest.Items.Any())
        return BadRequest("Invalid order request.");

    var order = new Order
    {
        UserId = orderRequest.UserId,
        OrderDate = DateTime.UtcNow,
        Status = "Pending",
        TotalAmount = orderRequest.Items.Sum(i => i.Price * i.Quantity),
        PrescriptionId = orderRequest.PrescriptionId
    };

    _context.Orders.Add(order);
    await _context.SaveChangesAsync();

    foreach (var item in orderRequest.Items)
    {
        _context.OrderItems.Add(new OrderItem
        {
            OrderId = order.Id,
            MedicineId = item.MedicineId,
            Quantity = item.Quantity,
            Price = item.Price
        });
    }

    await _context.SaveChangesAsync();
    return Ok(new { Message = "Order placed successfully", OrderId = order.Id });
}


        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetOrdersByUser(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Medicine)
                .Where(o => o.UserId == userId)
                .Select(o => new
                {
                    o.Id,
                    o.UserId,
                    o.OrderDate,
                    o.Status,
                    o.TotalAmount,
                    Items = o.Items.Select(i => new
                    {
                        i.Id,
                        i.MedicineId,
                        i.Quantity,
                        i.Price,
                        Medicine = new
                        {
                            i.Medicine.Id,
                            i.Medicine.Name,
                            i.Medicine.Description,
                            i.Medicine.Price
                        }
                    })
                })
                .ToListAsync();

            if (!orders.Any())
                return NotFound("No orders found for this user.");

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Medicine)
                .Where(o => o.Id == id)
                .Select(o => new
                {
                    o.Id,
                    o.UserId,
                    o.OrderDate,
                    o.Status,
                    o.TotalAmount,
                    Items = o.Items.Select(i => new
                    {
                        i.Id,
                        i.MedicineId,
                        i.Quantity,
                        i.Price,
                        Medicine = new
                        {
                            i.Medicine.Id,
                            i.Medicine.Name,
                            i.Medicine.Description,
                            i.Medicine.Price
                        }
                    })
                })
                .FirstOrDefaultAsync();

            if (order == null)
                return NotFound("Order not found.");

            return Ok(order);
        }
    }
}
