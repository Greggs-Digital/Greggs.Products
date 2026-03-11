namespace Greggs.Products.Api.Models;

using Greggs.Products.Application.Abstractions.Types;

public class ProductViewModel
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    public static ProductViewModel CreateNew(IProduct product)
    {
        return new ProductViewModel
        {
            Name = product.Name,
            Price = product.Price
        };
    }
}
