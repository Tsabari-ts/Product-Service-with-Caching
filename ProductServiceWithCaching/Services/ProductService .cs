using Product_Service_with_Caching.Models;
using Product_Service_with_Caching.Repositories;

namespace Product_Service_with_Caching.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IProductCacheService _cacheService;
        private readonly ILogger<ProductService> _logger;

        public ProductService(
            IProductRepository repository,
            IProductCacheService cacheService,
            ILogger<ProductService> logger)
        {
            _repository = repository;
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task<ApiResponse<Product?>> GetByIdAsync(Guid id)
        {
            try
            {
                var product = await _cacheService.GetOrAddAsync(
                    id,
                    () => _repository.GetByIdAsync(id)
                );

                if (product == null)
                    return ApiResponse<Product?>.Fail("Product not found");

                return ApiResponse<Product?>.Ok(product, "Product fetched successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching product {Id}", id);
                return ApiResponse<Product?>.Fail(ex.Message);
            }
        }

        public async Task<ApiResponse<List<Product>>> GetAllAsync()
        {
            try
            {
                var products = await _cacheService.GetAllOrAddAsync(
                    () => _repository.GetAllAsync()
                );

                return ApiResponse<List<Product>>.Ok(products, "Products fetched successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all products");
                return ApiResponse<List<Product>>.Fail(ex.Message);
            }
        }

        public async Task<ApiResponse<Product>> CreateAsync(CreateProductRequest req)
        {
            try
            {
                var product = new Product
                {
                    Id = Guid.NewGuid(),
                    Name = req.Name,
                    Description = req.Description,
                    Price = req.Price
                };

                await _repository.CreateAsync(product);

                _cacheService.Remove(product.Id); 

                _logger.LogInformation("Product {Id} created", product.Id);

                return ApiResponse<Product>.Ok(product, "Product created");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                return ApiResponse<Product>.Fail(ex.Message);
            }
        }

        public async Task<ApiResponse<Product>> UpdateAsync(Guid id, UpdateProductRequest req)
        {
            try
            {
                var existing = await _cacheService.GetOrAddAsync(
                    id,
                    () => _repository.GetByIdAsync(id)
                );

                if (existing == null)
                    return ApiResponse<Product>.Fail("Product not found");

                existing.Name = req.Name;
                existing.Description = req.Description;
                existing.Price = req.Price;

                await _repository.UpdateAsync(existing);

                _cacheService.Remove(id);

                _logger.LogInformation("Product {Id} updated", id);

                return ApiResponse<Product>.Ok(existing, "Product updated");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {Id}", id);
                return ApiResponse<Product>.Fail(ex.Message);
            }
        }

        public async Task<ApiResponse<bool>> DeleteAsync(Guid id)
        {
            try
            {
                var removed = await _repository.DeleteAsync(id);

                if (!removed)
                    return ApiResponse<bool>.Fail("Product not found");

                _cacheService.Remove(id);

                _logger.LogInformation("Product {Id} deleted", id);

                return ApiResponse<bool>.Ok(true, "Product deleted");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {Id}", id);
                return ApiResponse<bool>.Fail(ex.Message);
            }
        }
    }
}