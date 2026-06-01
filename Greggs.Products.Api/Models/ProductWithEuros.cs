namespace Greggs.Products.Api.Models;

public class ProductWithEuros
{
    public string Name { get; set; }
    public decimal PriceInPounds { get; set; }
    public decimal PriceInEuros { get; set; }
}
