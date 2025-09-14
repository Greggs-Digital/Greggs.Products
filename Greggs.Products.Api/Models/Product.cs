namespace Greggs.Products.Api.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal PriceInPounds { get; set; }
        public bool IsActive { get; set; } = true; // for soft-delete
    }
}
