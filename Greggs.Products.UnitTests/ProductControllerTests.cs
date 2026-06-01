using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Moq;
using Xunit;

namespace Greggs.Products.UnitTests;

public class ProductsControllerTests
{
    private readonly Mock<IProductsService> _productsServiceMock;
    private readonly Mock<ICurrencyConverter> _currencyConverterMock;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _productsServiceMock = new Mock<IProductsService>();
        _currencyConverterMock = new Mock<ICurrencyConverter>();
        _controller = new ProductsController(_productsServiceMock.Object, _currencyConverterMock.Object);
    }

    [Fact]
    public void Get_ReturnsProductsFromService()
    {
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Sausage Roll", PriceInPounds = 1m },
            new Product { Id = 2, Name = "Steak Bake", PriceInPounds = 1.2m }
        };
        _productsServiceMock.Setup(s => s.GetProducts(0, 5)).Returns(products);

        var result = _controller.GetProducts(0, 5).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("Sausage Roll", result[0].Name);
        Assert.Equal("Steak Bake", result[1].Name);
    }

    [Fact]
    public void Get_PassesPagingParameters()
    {
        _productsServiceMock.Setup(s => s.GetProducts(10, 3)).Returns(new List<Product>());

        _controller.GetProducts(10, 3).ToList();

        _productsServiceMock.Verify(s => s.GetProducts(10, 3), Times.Once);
    }

    [Fact]
    public void Get_ReturnsEmptyWhenNoProducts()
    {
        _productsServiceMock.Setup(s => s.GetProducts(0, 5)).Returns(new List<Product>());

        var result = _controller.GetProducts(0, 5).ToList();

        Assert.Empty(result);
    }

    [Fact]
    public void GetInEuros_ReturnsProductsWithEuroPrices()
    {
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Sausage Roll", PriceInPounds = 1m }
        };
        _productsServiceMock.Setup(s => s.GetProducts(0, 5)).Returns(products);
        _currencyConverterMock.Setup(c => c.ConvertToEuros(1m)).Returns(1.11m);

        var result = _controller.GetProductsInEuros(0, 5).ToList();

        Assert.Single(result);
        Assert.Equal("Sausage Roll", result[0].Name);
        Assert.Equal(1m, result[0].PriceInPounds);
        Assert.Equal(1.11m, result[0].PriceInEuros);
    }

    [Fact]
    public void GetInEuros_PreservesProductId()
    {
        var products = new List<Product>
        {
            new Product { Id = 42, Name = "Test", PriceInPounds = 2m }
        };
        _productsServiceMock.Setup(s => s.GetProducts(0, 5)).Returns(products);
        _currencyConverterMock.Setup(c => c.ConvertToEuros(2m)).Returns(2.22m);

        var result = _controller.GetProductsInEuros(0, 5).ToList();

        Assert.Equal(42, result[0].Id);
    }

    [Fact]
    public void GetInEuros_CallsCurrencyConverterForEachProduct()
    {
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "A", PriceInPounds = 1m },
            new Product { Id = 2, Name = "B", PriceInPounds = 2m }
        };
        _productsServiceMock.Setup(s => s.GetProducts(0, 5)).Returns(products);
        _currencyConverterMock.Setup(c => c.ConvertToEuros(It.IsAny<decimal>())).Returns(0m);

        _controller.GetProductsInEuros(0, 5).ToList();

        _currencyConverterMock.Verify(c => c.ConvertToEuros(1m), Times.Once);
        _currencyConverterMock.Verify(c => c.ConvertToEuros(2m), Times.Once);
    }
}
