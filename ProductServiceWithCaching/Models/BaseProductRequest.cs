using System.ComponentModel.DataAnnotations;

namespace Product_Service_with_Caching.Models
{
    public class BaseProductRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 1000000)]
        public decimal Price { get; set; }
    }

    public class CreateProductRequest : BaseProductRequest { }

    public class UpdateProductRequest : BaseProductRequest { }
}