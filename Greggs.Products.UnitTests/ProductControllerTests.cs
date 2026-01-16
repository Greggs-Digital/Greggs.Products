using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using Xunit;

namespace Greggs.Products.UnitTests;

public class ProductControllerTests
{
    private readonly ProductController _controller;
    private readonly Mock<ILogger<ProductController>> _mocklogger;
    private readonly Mock<IDataAccess<Product>> _mockDataAccess;
    private readonly Mock<ICurrencyService> _mockCurrencyService;

    public ProductControllerTests()
    {
        _mocklogger = new Mock<ILogger<ProductController>>();
        _mockDataAccess = new Mock<IDataAccess<Product>>();
        _mockCurrencyService = new Mock<ICurrencyService>();
        _controller = new ProductController(_mocklogger.Object, _mockDataAccess.Object, _mockCurrencyService.Object);
    }

    [Fact]
    public void ProductController_Get_CallsProductAccess_List_Once()
    {
        // Arrange
        int pageStart = 0;
        int pageSize = 5;
        // Act
        var result = _controller.Get(pageStart, pageSize);
        // Assert
        _mockDataAccess.Verify(m => m.List(It.IsAny<int?>(), It.IsAny<int?>()), Times.Once);
    }

    [Fact]
    public void ProductController_Get_CallsProductAccess_List_WithCorrectParametersOnce()
    {
        // Arrange
        int pageStart = 2;
        int pageSize = 3;
        // Act
        var result = _controller.Get(pageStart, pageSize);
        // Assert
        _mockDataAccess.Verify(m => m.List(pageStart, pageSize), Times.Once);
    }

    [Fact]
    public void ProductController_Get_ReturnsIEnumerableOfProducts()
    {
        // Arrange
        int pageStart = 0;
        int pageSize = 2;
        var products = new List<Product>
        {
            new() { Name = "Product1", PriceInPounds = 1.0m, PriceInEuros = 1.1m },
            new() { Name = "Product2", PriceInPounds = 2.0m, PriceInEuros = 2.2m }
        };

        _mockDataAccess.Setup(m => m.List(pageStart, pageSize)).Returns(products);
        // Act
        var result = _controller.Get(pageStart, pageSize);
        // Assert
        Assert.NotNull(result);
        Assert.IsAssignableFrom<IEnumerable<Product>>(result);
    }    
}