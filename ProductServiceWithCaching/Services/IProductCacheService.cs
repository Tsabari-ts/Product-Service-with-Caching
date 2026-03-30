using Product_Service_with_Caching.Models;

namespace Product_Service_with_Caching.Services
{
    public interface IProductCacheService
    {
        Task<Product?> GetOrAddAsync(Guid id, Func<Task<Product?>> factory);
        Task<List<Product>> GetAllOrAddAsync(Func<Task<List<Product>>> factory);
        void Remove(Guid id);
        void ClearAll();
    }
}