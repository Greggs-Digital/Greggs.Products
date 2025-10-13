namespace Greggs.Products.Api.Models
{
    public class ProductDto
    {
        public string Name { get; set; }
        public decimal OriginalPriceInPounds { get; set; }

        public decimal Price { get; set; }
        public string Currency { get; set; }
    }
}
