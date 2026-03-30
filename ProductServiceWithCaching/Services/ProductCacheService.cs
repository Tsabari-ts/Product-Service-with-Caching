using Microsoft.Extensions.Caching.Memory;
using Product_Service_with_Caching.Models;

namespace Product_Service_with_Caching.Services
{
    public class ProductCacheService : IProductCacheService
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<ProductCacheService> _logger;

        private static readonly TimeSpan AbsoluteExpiration = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan SlidingExpiration = TimeSpan.FromMinutes(2);

        public ProductCacheService(IMemoryCache cache, ILogger<ProductCacheService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        private string GetProductKey(Guid id) => $"product_{id}";
        private const string AllProductsKey = "all_products";

        public async Task<Product?> GetOrAddAsync(Guid id, Func<Task<Product?>> factory)
        {
            var key = GetProductKey(id);

            if (_cache.TryGetValue(key, out Product? cached))
            {
                _logger.LogInformation("Cache HIT for product {Id}", id);
                return cached;
            }

            _logger.LogInformation("Cache MISS for product {Id}", id);

            var product = await factory();

            if (product != null)
            {
                _cache.Set(key, product, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = AbsoluteExpiration,
                    SlidingExpiration = SlidingExpiration
                });
            }

            return product;
        }

        public async Task<List<Product>> GetAllOrAddAsync(Func<Task<List<Product>>> factory)
        {
            if (_cache.TryGetValue(AllProductsKey, out List<Product>? cached))
            {
                _logger.LogInformation("Cache HIT for all products");
                return cached!;
            }

            _logger.LogInformation("Cache MISS for all products");

            var products = await factory();

            _cache.Set(AllProductsKey, products, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = AbsoluteExpiration,
                SlidingExpiration = SlidingExpiration
            });

            return products;
        }

        public void Remove(Guid id)
        {
            _cache.Remove(GetProductKey(id));
            ClearAll();
        }

        public void ClearAll()
        {
            _cache.Remove(AllProductsKey);
        }
    }
}