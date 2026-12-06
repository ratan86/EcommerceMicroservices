using OrderService.DTOs;

namespace OrderService.Clients
{
    public interface ICustomerApiClient
    {
        Task<CustomerDto?> GetCustomerByIdAsync(int customerId);
    }
}
