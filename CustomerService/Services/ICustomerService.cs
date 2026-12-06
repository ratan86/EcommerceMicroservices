using CustomerService.Models;

namespace CustomerService.Services;

public interface ICustomerService
{
    Task<List<Customer>> GetAllCustomersAsync();

    Task<Customer?> GetCustomerByIdAsync(int customerId);

    Task<Customer> CreateCustomerAsync(Customer customer);
}