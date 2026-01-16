using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Greggs.Products.UnitTests;

public class ProductControllerTests
{
    private readonly ProductController _controller;
    private readonly Mock<ILogger<ProductController>> _mocklogger;
    private readonly Mock<IDataAccess<Product>> _mockDataAccess;

    public ProductControllerTests()
    {
        _mocklogger = new Mock<ILogger<ProductController>>();
        _mockDataAccess = new Mock<IDataAccess<Product>>();
        _controller = new ProductController(_mocklogger.Object, _mockDataAccess.Object);
    }

    [Fact]
    public void ProductController_Get_CallsProductAccessListOnce()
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
    public void ProductController_Get_CallsProductAccessListWithCorrectParametersOnce()
    {
        // Arrange
        int pageStart = 0;
        int pageSize = 5;
        // Act
        var result = _controller.Get(pageStart, pageSize);
        // Assert
        _mockDataAccess.Verify(m => m.List(pageStart, pageSize), Times.Once);
    }
}