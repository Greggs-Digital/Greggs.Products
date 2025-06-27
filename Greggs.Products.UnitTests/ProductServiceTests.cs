using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Moq;
using Xunit;

namespace Greggs.Products.UnitTests;

public class ProductServiceTests
{
    private static Product CreateProduct(string name, decimal price) => new() { Name = name, PriceInPounds = price };

    [Fact]
    public void GetProducts_ShouldReturnPricesInGbp_WhenCurrencyIsGbp()
    {
        var products = new List<Product> { CreateProduct("Sausage Roll", 2m) };
        var dataAccessMock = new Mock<IDataAccess<Product>>();
        dataAccessMock.Setup(d => d.List(null, null)).Returns(products);

        var service = new ProductService(dataAccessMock.Object);

        var result = service.GetProducts("GBP", null, null).ToList();

        Assert.Single(result);
        Assert.Equal(2m, result[0].Price);
        Assert.Equal("GBP", result[0].Currency);
    }

    [Fact]
    public void GetProducts_ShouldReturnConvertedPrices_WhenCurrencyIsEur()
    {
        var products = new List<Product> { CreateProduct("Sausage Roll", 2m) };
        var dataAccessMock = new Mock<IDataAccess<Product>>();
        dataAccessMock.Setup(d => d.List(null, null)).Returns(products);

        var service = new ProductService(dataAccessMock.Object);

        var result = service.GetProducts("EUR", null, null).ToList();

        Assert.Single(result);
        Assert.Equal(2m * 1.11m, result[0].Price);
        Assert.Equal("EUR", result[0].Currency);
    }

    [Fact]
    public void GetProducts_ShouldRespectPagingParameters()
    {
        var products = Enumerable.Range(1, 10)
            .Select(i => CreateProduct($"Item {i}", i))
            .ToList();

        var dataAccessMock = new Mock<IDataAccess<Product>>();
        dataAccessMock.Setup(d => d.List(2, 3)).Returns(products.Skip(2).Take(3));

        var service = new ProductService(dataAccessMock.Object);

        var result = service.GetProducts("GBP", 2, 3).ToList();

        Assert.Equal(3, result.Count);
        Assert.Equal("Item 3", result[0].Name);
        Assert.Equal("Item 5", result[2].Name);
    }
} 