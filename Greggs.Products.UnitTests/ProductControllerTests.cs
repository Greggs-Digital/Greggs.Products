using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Dtos;
using Greggs.Products.Api.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Greggs.Products.UnitTests;

public class ProductControllerTests
{
    [Fact]
    public void Get_ShouldReturnProductsFromService()
    {
        var expectedProducts = new List<ProductDto>
        {
            new() { Name = "Item 1", Price = 1m, Currency = "GBP" },
            new() { Name = "Item 2", Price = 2m, Currency = "GBP" }
        };

        var loggerMock = new Mock<ILogger<ProductController>>();
        var serviceMock = new Mock<IProductService>();
        serviceMock.Setup(s => s.GetProducts("GBP", 0, 5)).Returns(expectedProducts);

        var controller = new ProductController(loggerMock.Object, serviceMock.Object);

        var result = controller.Get("GBP", 0, 5).ToList();

        Assert.Equal(expectedProducts.Count, result.Count);
        Assert.Equal(expectedProducts[0].Name, result[0].Name);
        serviceMock.Verify(s => s.GetProducts("GBP", 0, 5), Times.Once);
    }

    [Fact]
    public void Get_ShouldReturnEuroCurrency_WhenCurrencyIsEur()
    {
        var expectedProducts = new List<ProductDto>
        {
            new() { Name = "Item 1", Price = 1.11m, Currency = "EUR" }
        };

        var loggerMock = new Mock<ILogger<ProductController>>();
        var serviceMock = new Mock<IProductService>();
        serviceMock.Setup(s => s.GetProducts("EUR", 0, 5)).Returns(expectedProducts);

        var controller = new ProductController(loggerMock.Object, serviceMock.Object);

        var result = controller.Get("EUR", 0, 5).ToList();

        Assert.Single(result);
        Assert.Equal("EUR", result[0].Currency);
        serviceMock.Verify(s => s.GetProducts("EUR", 0, 5), Times.Once);
    }
} 