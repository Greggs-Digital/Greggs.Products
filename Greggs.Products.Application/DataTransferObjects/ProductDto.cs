using Greggs.Products.Application.Abstractions.Types;
using Greggs.Products.Domain.Models;

namespace Greggs.Products.Application.DataTransferObjects;

internal class ProductDto : IProduct
{
    public string Name { get; init; }
    public decimal Price { get; init; }

    public static ProductDto CreateNewFromDomainModelWithExchangeRate(Product product, decimal currencyToExchangeTo)
    {
        return new ProductDto
        {
            Name = product.Name,
            Price = product.PriceInPounds * currencyToExchangeTo
        };
    }
}