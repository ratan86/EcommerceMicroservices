using ProductService.Models;

namespace ProductService.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int productId);
        Task<Product> CreateAsync(Product product);
    }
}
