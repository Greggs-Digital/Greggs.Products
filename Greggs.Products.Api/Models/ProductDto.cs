namespace Greggs.Products.Api.Models;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal PriceInPounds { get; set; }
    public decimal PriceInEuros { get; set; }
}