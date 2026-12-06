using OrderService.Models;
using OrderService.Repositories;
using OrderService.Clients;

namespace OrderService.Services
{
    public class OrderManager : IOrderService
    {
        private readonly IOrderRepository _repository;

        private readonly ICustomerApiClient _customerApiClient;
        private readonly IProductApiClient _productApiClient;

        public OrderManager(IOrderRepository repository,
            ICustomerApiClient customerApiClient,
            IProductApiClient productApiClient)
        {
            _repository = repository;
            _customerApiClient = customerApiClient;
            _productApiClient = productApiClient;   
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            return await _repository.CreateAsync(order);
        }

        public async Task<Order?> CreateOrderWithValidationAsync(Order order)
        {
            var customer = await _customerApiClient
                .GetCustomerByIdAsync(order.CustomerId);

            if (customer == null)
                return null;

            var product = await _productApiClient
                .GetProductByIdAsync(order.ProductId);

            if (product == null)
                return null;

            order.TotalAmount = product.Price * order.Quantity;
            order.OrderDate = DateTime.UtcNow;
            order.Status = "Created";

            return await _repository.CreateAsync(order);
        }
    }
}
