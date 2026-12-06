using OrderService.DTOs;

namespace OrderService.Clients;

public class ProductApiClient : IProductApiClient
{
    private readonly HttpClient _httpClient;

    public ProductApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ProductDto?> GetProductByIdAsync(int productId)
    {
        return await _httpClient.GetFromJsonAsync<ProductDto>(
            $"api/Product/{productId}");
    }
}