using MyWebApi.DTOs;
using MyWebApi.Models;
using MyWebApi.Services.Interfaces;

namespace MyWebApi.Services
{
    public class OrderService : IOrderService
    {
        public List<OrderDto> GetOrders()
        {
            var orders = new List<Order>
            {
                new Order { Id = 1, CustomerName = "Ali", Amount = 5000 },
                new Order { Id = 2, CustomerName = "Ahmed", Amount = 8000 }
            };

            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                CustomerName = o.CustomerName
            }).ToList();
        }
    }
}
