using MyWebApi.DTOs;

namespace MyWebApi.Services.Interfaces
{
    public interface IOrderService
    {
        List<OrderDto> GetAll();
        OrderDto GetById(int id);
        void Create(CreateOrderDto dto);
        void Update(int id, CreateOrderDto dto);
        void Delete(int id);
    }
}
