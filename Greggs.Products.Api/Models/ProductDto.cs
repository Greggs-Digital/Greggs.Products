namespace Greggs.Products.Api.Models
{
    public class ProductDto
    {
        public string Name { get; set; } = default!;
        public decimal PriceGbp { get; set; }
        public decimal? PriceEur { get; set; }
    }
}
