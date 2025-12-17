using MyWebApi.DTOs;

namespace MyWebApi.Services.Interfaces
{
    public interface IOrderService
    {
        List<OrderDto> GetOrders();
    }
}
