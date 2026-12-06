using ProductService.Models;
using ProductService.Repositories;

namespace ProductService.Services
{
    public class ProductManager : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductManager(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await _repository.GetByIdAsync(productId);
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            return await _repository.CreateAsync(product);
        }
    }
}
