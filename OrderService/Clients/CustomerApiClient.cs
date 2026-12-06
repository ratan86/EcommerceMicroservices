using OrderService.DTOs;

namespace OrderService.Clients
{
    public class CustomerApiClient : ICustomerApiClient
    {
        private readonly HttpClient _httpClient;

        public CustomerApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(int customerId)
        {
            return await _httpClient.GetFromJsonAsync<CustomerDto>(
                $"api/Customer/{customerId}");
        }
    }
}
