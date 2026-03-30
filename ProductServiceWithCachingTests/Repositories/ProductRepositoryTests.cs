using Product_Service_with_Caching.Models;
using Product_Service_with_Caching.Repositories;

namespace ProductServiceWithCachingTests.Repositories
{
    public class ProductRepositoryTests
    {
        [Fact]
        public async Task CRUD_Operations_WorkCorrectly()
        {
            var repo = new ProductRepository();

            var product = new Product { Id = Guid.NewGuid(), Name = "Test", Price = 123 };
            await repo.CreateAsync(product);

            var fetched = await repo.GetByIdAsync(product.Id);
            Assert.Equal(product.Id, fetched!.Id);

            product.Name = "Updated";
            await repo.UpdateAsync(product);
            fetched = await repo.GetByIdAsync(product.Id);
            Assert.Equal("Updated", fetched!.Name);

            var all = await repo.GetAllAsync();
            Assert.Contains(all, p => p.Id == product.Id);

            var deleted = await repo.DeleteAsync(product.Id);
            Assert.True(deleted);
            fetched = await repo.GetByIdAsync(product.Id);
            Assert.Null(fetched);
        }
    }
}