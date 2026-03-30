using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Product_Service_with_Caching.Models;
using Product_Service_with_Caching.Services;

namespace ProductServiceWithCachingTests.Cache
{
    public class ProductCacheServiceTests
    {
        private readonly IMemoryCache _cache = new MemoryCache(new MemoryCacheOptions());
        private readonly Mock<ILogger<ProductCacheService>> _loggerMock = new();

        [Fact]
        public async Task GetOrAddAsync_CacheMiss_AddsToCache()
        {
            var service = new ProductCacheService(_cache, _loggerMock.Object);
            var id = Guid.NewGuid();
            var product = new Product { Id = id, Name = "Laptop" };

            var result = await service.GetOrAddAsync(id, () => Task.FromResult<Product?>(product));

            Assert.Equal(product, result);
        }

        [Fact]
        public async Task Remove_RemovesItemFromCache()
        {
            var service = new ProductCacheService(_cache, _loggerMock.Object);
            var id = Guid.NewGuid();
            var product = new Product { Id = id, Name = "Laptop" };

            await service.GetOrAddAsync(id, () => Task.FromResult<Product?>(product));
            service.Remove(id);

            var exists = _cache.TryGetValue($"product_{id}", out _);
            Assert.False(exists);
        }
    }
}