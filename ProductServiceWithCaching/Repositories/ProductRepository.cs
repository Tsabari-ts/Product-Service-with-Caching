using Product_Service_with_Caching.Models;

namespace Product_Service_with_Caching.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly Dictionary<Guid, Product> _products = new();

        public ProductRepository()
        {
            var p1 = new Product { Id = Guid.NewGuid(), Name = "Laptop", Description = "Gaming Laptop", Price = 5000 };
            var p2 = new Product { Id = Guid.NewGuid(), Name = "Mouse", Description = "Wireless Mouse", Price = 150 };
            var p3 = new Product { Id = Guid.NewGuid(), Name = "Keyboard", Description = "Mechanical Keyboard", Price = 350 };

            _products[p1.Id] = p1;
            _products[p2.Id] = p2;
            _products[p3.Id] = p3;
        }

        public Task<Product?> GetByIdAsync(Guid id)
        {
            _products.TryGetValue(id, out var product);
            return Task.FromResult(product);
        }

        public Task<List<Product>> GetAllAsync()
        {
            return Task.FromResult(new List<Product>(_products.Values));
        }

        public Task CreateAsync(Product product)
        {
            _products[product.Id] = product;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Product product)
        {
            _products[product.Id] = product;
            return Task.CompletedTask;
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            var removed = _products.Remove(id);
            return Task.FromResult(removed);
        }
    }
}