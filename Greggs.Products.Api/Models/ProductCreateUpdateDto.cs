using System.ComponentModel.DataAnnotations;

namespace Greggs.Products.Api.Models
{
    public class ProductCreateUpdateDto
    {
        [Required, StringLength(200)]
        public string Name { get; set; }

        [Range(0, 1_000_000)]
        public decimal PriceInPounds { get; set; }
    }
}
