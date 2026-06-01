namespace Greggs.Products.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PriceInPounds { get; set; }
}