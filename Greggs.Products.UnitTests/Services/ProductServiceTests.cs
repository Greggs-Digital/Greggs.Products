using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using NSubstitute;
using Xunit;

namespace Greggs.Products.UnitTests.Services;

public class ProductServiceTests
{
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        var dataAccess = Substitute.For<IDataAccess<Product>>();
        _productService = new ProductService(dataAccess);

        var allProducts = new List<Product>
        {
            new() { Name = "A", PriceInPounds = 1m },
            new() { Name = "B", PriceInPounds = 2m },
            new() { Name = "C", PriceInPounds = 3m },
            new() { Name = "D", PriceInPounds = 4m },
            new() { Name = "E", PriceInPounds = 5m }
        };

        dataAccess.List(0, int.MaxValue).Returns(allProducts);
    }

    [Theory]
    [InlineData(0, 2, "A", "B")]
    [InlineData(1, 3, "B", "C")]
    [InlineData(3, 5, "D", "E")]
    [InlineData(0, 10, "A", "B")]
    public void GetProductsReturnsCorrectPagedProducts(int pageStart, int pageSize, string firstName, string secondName)
    {
        var result = _productService.GetProducts(pageStart, pageSize).ToList();

        Assert.True(result.Count <= pageSize);
        Assert.Equal(firstName, result[0].Name);
        Assert.Equal(secondName, result[1].Name);
    }

    [Theory]
    [InlineData(0, 2, 1.11, 2.22)]
    [InlineData(1, 2, 2.22, 3.33)]
    public void GetProductsInEurosConvertsPricesCorrectly(int pageStart, int pageSize, decimal firstPrice, decimal secondPrice)
    {
        var result = _productService.GetProductsInEuros(pageStart, pageSize).ToList();

        Assert.Equal(firstPrice, result[0].PriceInPounds);
        Assert.Equal(secondPrice, result[1].PriceInPounds);
    }
}