using Microsoft.Extensions.Logging;
using Moq;
using Product_Service_with_Caching.Models;
using Product_Service_with_Caching.Repositories;
using Product_Service_with_Caching.Services;

namespace ProductServiceWithCachingTests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repoMock = new();
        private readonly Mock<IProductCacheService> _cacheMock = new();
        private readonly Mock<ILogger<ProductService>> _loggerMock = new();

        [Fact]
        public async Task GetByIdAsync_ProductExists_ReturnsProduct()
        {
            var productId = Guid.NewGuid();
            var product = new Product { Id = productId, Name = "Laptop", Price = 1000 };

            _cacheMock.Setup(c => c.GetOrAddAsync(productId, It.IsAny<Func<Task<Product?>>>())).ReturnsAsync(product);

            var service = new ProductService(_repoMock.Object, _cacheMock.Object, _loggerMock.Object);

            var result = await service.GetByIdAsync(productId);

            Assert.True(result.Success);
            Assert.Equal(productId, result.Data!.Id);
        }

        [Fact]
        public async Task GetByIdAsync_ProductNotFound_ReturnsFail()
        {
            var productId = Guid.NewGuid();
            _cacheMock.Setup(c => c.GetOrAddAsync(productId, It.IsAny<Func<Task<Product?>>>())).ReturnsAsync((Product?)null);

            var service = new ProductService(_repoMock.Object, _cacheMock.Object, _loggerMock.Object);

            var result = await service.GetByIdAsync(productId);

            Assert.False(result.Success);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task CreateAsync_ProductCreated_ReturnsProduct()
        {
            var req = new CreateProductRequest { Name = "Laptop", Description = "Gaming", Price = 5000 };

            var service = new ProductService(_repoMock.Object, _cacheMock.Object, _loggerMock.Object);
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

            var result = await service.CreateAsync(req);

            Assert.True(result.Success);
            Assert.Equal(req.Name, result.Data!.Name);
        }

        [Fact]
        public async Task UpdateAsync_ProductUpdated_RemovesCache()
        {            
            var productId = Guid.NewGuid();
            var existing = new Product { Id = productId, Name = "Old", Price = 100 };

            var req = new UpdateProductRequest
            {
                Name = "New",
                Description = "Desc",
                Price = 200
            };

            _repoMock.Setup(r => r.GetByIdAsync(productId)).ReturnsAsync(existing);
            _repoMock.Setup(r => r.UpdateAsync(existing)).Returns(Task.CompletedTask);

            _cacheMock
                .Setup(c => c.GetOrAddAsync(productId, It.IsAny<Func<Task<Product?>>>()))
                .ReturnsAsync(existing);

            var service = new ProductService(_repoMock.Object, _cacheMock.Object, _loggerMock.Object);

            var result = await service.UpdateAsync(productId, req);

            Assert.True(result.Success);
            Assert.Equal("New", result.Data!.Name);
            Assert.Equal(req.Description, result.Data.Description);
            Assert.Equal(req.Price, result.Data.Price);

            _repoMock.Verify(r => r.UpdateAsync(existing), Times.Once);

            _cacheMock.Verify(c => c.Remove(It.Is<Guid>(id => id == productId)), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ProductDeleted_RemovesCache()
        {
            var productId = Guid.NewGuid();
            _repoMock.Setup(r => r.DeleteAsync(productId)).ReturnsAsync(true);

            var service = new ProductService(_repoMock.Object, _cacheMock.Object, _loggerMock.Object);
            var result = await service.DeleteAsync(productId);

            Assert.True(result.Success);
            _cacheMock.Verify(c => c.Remove(productId), Times.Once);
        }
    }
}