using MyWebApi.DTOs;
using MyWebApi.Models;
using MyWebApi.Services.Interfaces;

namespace MyWebApi.Services
{
    public class OrderService : IOrderService
    {
        private static List<Order> orders = new();
        public List<OrderDto> GetAll()
        {
            //var orders = new List<Order>
            //{
            //    new Order { Id = 1, CustomerName = "Ali", Amount = 5000 },
            //    new Order { Id = 2, CustomerName = "Ahmed", Amount = 8000 },
            //    new Order { Id = 3, CustomerName = "Hamza", Amount = 9000 }
            //};

            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                CustomerName = o.CustomerName,
                Amount = o.Amount,
            }).ToList();
        }

        public OrderDto GetById(int id)
        {
            var order = orders.FirstOrDefault(o => o.Id == id);
            return new OrderDto
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                Amount = order.Amount
            };
        }

        public void Create(CreateOrderDto dto)
        {
            orders.Add(new Order
            {
                Id = orders.Count + 1,
                CustomerName = dto.CustomerName,
                Amount = dto.Amount,
            });
        }

        public void Update(int id, CreateOrderDto dto)
        {
            var order = orders.First(o => o.Id == id);
            order.CustomerName = dto.CustomerName;
            order.Amount = dto.Amount;
        }

        public void Delete(int id)
        {
            var order = orders.First(o => o.Id == id);
            orders.Remove(order);
        }
    }
}
