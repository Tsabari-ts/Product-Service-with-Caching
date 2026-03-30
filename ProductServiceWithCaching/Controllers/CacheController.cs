using Microsoft.AspNetCore.Mvc;
using Product_Service_with_Caching.Models;
using Product_Service_with_Caching.Services;

namespace ProductServiceWithCaching.Controllers
{
    [ApiController]
    [Route("api/cache")]
    public class CacheController : ControllerBase
    {
        private readonly IProductCacheService _cacheService;

        public CacheController(IProductCacheService cacheService)
        {
            _cacheService = cacheService;
        }

        [HttpDelete("{id}")]
        public IActionResult InvalidateProductCache(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest(ApiResponse<Product>.Fail("Invalid product ID"));

            _cacheService.Remove(id);
            return Ok(new { message = $"Cache for product {id} invalidated." });
        }

        [HttpDelete("all")]
        public IActionResult InvalidateAllCache()
        {
            _cacheService.ClearAll();
            return Ok(new { message = "All cache invalidated." });
        }
    }
}