using ProductService.Models;

namespace ProductService.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();

        Task<Product?> GetProductByIdAsync(int productId);

        Task<Product> CreateProductAsync(Product product);
    }
}
