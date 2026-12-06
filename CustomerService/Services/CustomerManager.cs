using CustomerService.Models;
using CustomerService.Repositories;

namespace CustomerService.Services;

public class CustomerManager : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerManager(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await _repository.GetAllAsync();
    }
    public async Task<Customer?> GetCustomerByIdAsync(int customerId)
    {
        return await _repository.GetByIdAsync(customerId);
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        return await _repository.CreateAsync(customer);
    }
}