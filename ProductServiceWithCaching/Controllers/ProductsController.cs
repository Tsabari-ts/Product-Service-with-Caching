using Microsoft.AspNetCore.Mvc;
using Product_Service_with_Caching.Models;
using Product_Service_with_Caching.Services;

namespace Product_Service_with_Caching.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest(ApiResponse<Product>.Fail("Invalid product ID"));

            var response = await _service.GetByIdAsync(id);
            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<CreateProductRequest>.Fail("Validation failed"));

            var response = await _service.CreateAsync(req);
            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<UpdateProductRequest>.Fail("Validation failed"));

            var response = await _service.UpdateAsync(id, req);
            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest(ApiResponse<bool>.Fail("Invalid product ID"));

            var response = await _service.DeleteAsync(id);
            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
    }
}