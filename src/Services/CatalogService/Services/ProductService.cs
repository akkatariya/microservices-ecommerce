using CatalogService.Models;
using CatalogService.Repositories;

namespace CatalogService.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Product> CreateAsync(Product product)
        {
            return await _repo.CreateAsync(product);
        }

        public async Task<bool> UpdateAsync(int id, Product product)
        {
            var existingProduct = await _repo.GetByIdAsync(id);
            if (existingProduct == null) return false;
            
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Category = product.Category;
            existingProduct.StockQuantity = product.StockQuantity;
            return await _repo.UpdateAsync(existingProduct);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _repo.DeleteAsync(id);
        }        
    }
}
