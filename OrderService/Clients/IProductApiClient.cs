using OrderService.DTOs;

namespace OrderService.Clients;

public interface IProductApiClient
{
    Task<ProductDto?> GetProductByIdAsync(int productId);
}