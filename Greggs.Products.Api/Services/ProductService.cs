using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.Services;

public class ProductService : IProductService
{
    private readonly IDataAccess<Product> _productAccess;
    private const decimal GbpToEurRate = 1.11m;

    public ProductService(IDataAccess<Product> productAccess)
    {
        _productAccess = productAccess;
    }

    public IEnumerable<Product> GetProducts(int pageStart, int pageSize)
    {
        var allProducts = _productAccess.List(0, int.MaxValue).ToList(); 
        if (pageSize > allProducts.Count)
            pageSize = allProducts.Count;

        return allProducts.Skip(pageStart).Take(pageSize);
    }

    public IEnumerable<Product> GetProductsInEuros(int pageStart, int pageSize)
    {
        return GetProducts(pageStart, pageSize)
            .Select(p => new Product
            {
                Name = p.Name,
                PriceInPounds = decimal.Round(p.PriceInPounds * GbpToEurRate, 2)
            });
    }
}
