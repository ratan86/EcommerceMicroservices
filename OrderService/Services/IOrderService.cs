using OrderService.Models;

namespace OrderService.Services
{
    public interface IOrderService
    {
        Task<List<Order>> GetAllOrdersAsync();

        Task<Order> CreateOrderAsync(Order order);

        Task<Order?> CreateOrderWithValidationAsync(Order order);
    }
}
