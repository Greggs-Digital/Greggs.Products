using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Greggs.Products.UnitTests;

public class ProductControllerTests
{
    private readonly Mock<IDataAccess<Product>> _productAccessMock;
    private readonly Mock<ICurrencyConversionService> _currencyServiceMock;
    private readonly Mock<ILogger<ProductController>> _loggerMock;
    private readonly ProductController _productController;

    public ProductControllerTests()
    {
        _productAccessMock = new Mock<IDataAccess<Product>>();
        _currencyServiceMock = new Mock<ICurrencyConversionService>();
        _loggerMock = new Mock<ILogger<ProductController>>();
        _productController = new ProductController(
            _loggerMock.Object,
            _productAccessMock.Object,
            _currencyServiceMock.Object
        );
    }

    [Fact]
    public void Get_ReturnsProductsFromDataAccess()
    {
        var mockProducts = new List<Product>() {
            new() { Name = "Sausage Roll", PriceInPounds = 1m },
            new() { Name = "Vegan Sausage Roll", PriceInPounds = 1.1m },
        };
        _productAccessMock.Setup(m => m.List(0, 5)).Returns(mockProducts);

        var result = _productController.Get();

        Assert.Equal(2, result.Count());
        Assert.Equal("Sausage Roll", result.First().Name);
        Assert.Equal(1m, result.First().PriceInPounds);
    }

    [Fact]
    public void Get_CallsDataAccessWithCorrectParameters()
    {
        _productAccessMock.Setup(m => m.List(0, 5)).Returns(new List<Product>());
        var result = _productController.Get();
        _productAccessMock.Verify(m => m.List(0, 5), Times.Once);
    }

    [Fact]
    public void Get_ReturnsEmptyList_WhenNoProducts()
    {
        _productAccessMock.Setup(m => m.List(0, 5)).Returns(new List<Product>());

        var result = _productController.Get();

        Assert.Empty(result);
    }

    [Fact]
    public void GetCurrencyEur_ReturnsProductsFromDataAccessWithEuroPrices()
    {
        var mockProducts = new List<Product>() {
            new() { Name = "Sausage Roll", PriceInPounds = 1m },
        };
        _productAccessMock.Setup(m => m.List(0, 5)).Returns(mockProducts);
        _currencyServiceMock.Setup(m => m.ConvertCurrency(It.IsAny<decimal>(), "EUR"))
            .Returns<decimal, string>((amount, _) => amount * 2m);

        var result = _productController.GetInEuros();

        var product = result.Single();
        Assert.Equal("Sausage Roll", product.Name);
        Assert.Equal(1m, product.PriceInPounds);
        Assert.Equal(2m, product.PriceInEuros);
        _currencyServiceMock.Verify(m => m.ConvertCurrency(1m, "EUR"), Times.Once);
    }

    [Fact]
    public void GetCurrencyEur_CallsCurrencyServiceForEachProduct()
    {
        var mockProducts = new List<Product>() {
            new() { Name = "Sausage Roll", PriceInPounds = 1m },
            new() { Name = "Vegan Sausage Roll", PriceInPounds = 1.1m },
        };
        _productAccessMock.Setup(m => m.List(0, 5)).Returns(mockProducts);
        _currencyServiceMock.Setup(m => m.ConvertCurrency(It.IsAny<decimal>(), "EUR"))
            .Returns<decimal, string>((amount, _) => amount * 2m);

        var result = _productController.GetInEuros().ToList();

        _currencyServiceMock.Verify(m => m.ConvertCurrency(1m, "EUR"), Times.Once);
        _currencyServiceMock.Verify(m => m.ConvertCurrency(1.1m, "EUR"), Times.Once);
    }
}