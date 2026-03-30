using Product_Service_with_Caching.Models;

namespace Product_Service_with_Caching.Services
{
    public interface IProductService
    {
        Task<ApiResponse<Product?>> GetByIdAsync(Guid id);
        Task<ApiResponse<List<Product>>> GetAllAsync();
        Task<ApiResponse<Product>> CreateAsync(CreateProductRequest product);
        Task<ApiResponse<Product>> UpdateAsync(Guid id, UpdateProductRequest product);
        Task<ApiResponse<bool>> DeleteAsync(Guid id);
    }
}