using Xunit;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Models;
using Microsoft.Extensions.Logging;
using Moq;


namespace Greggs.Products.UnitTests;

public class ProductControllerTests
{
    [Fact]
    public void ConvertCurrency_ReturnsExpectedConvertedValue()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<ProductController>>();
        var dataAccessMock = new Mock<IDataAccess<Product>>();
        var controller = new ProductController(dataAccessMock.Object);
        decimal amount = 1.50m;
        decimal rate = 1.1m;

        // Act
        var result = controller.ConvertCurrency(amount, rate);

        // Assert
        Assert.Equal(1.65m, result);
    }

    [Fact]
    public void Get_ReturnProductsWithConvertedEuroPrices()
    {
        // Arrange
        var products = new List<Product>
            {
                new Product { Name = "Yum Yum", PriceInPounds = 1.0m },
                new Product { Name = "Steak Bake", PriceInPounds = 2.0m }
            };
        var dataAccessMock = new Mock<IDataAccess<Product>>();
        dataAccessMock.Setup(d => d.List).Returns(products);
        var controller = new ProductController(dataAccessMock.Object);

        // Act
        var result = controller.Get(0, 2).ToList();

        // Assert
        Assert.NotNull(products);
        Assert.Equal(2, result.Count);
        Assert.Equal("Yum Yum", result[0].Name);
        Assert.Equal(1.1m, result[0].PriceInEuros);
        Assert.Equal("Steak Bake", result[1].Name);
        Assert.Equal(2.2m, result[1].PriceInEuros);
        Assert.Equal(Math.Round(2.0m * 1.1m, 2), result[1].PriceInEuros);
        Assert.All(result, p => Assert.True(p.PriceInEuros > 0));
    }

    [Theory]
    [InlineData(1.0, 0)]
    [InlineData(2.0, -1.1)]
    public void ConvertCurrency_InvalidRate_ThrowsArgumentException(decimal amount, decimal rate)
    {
        // Arrange
        var controller = new ProductController(null);


        // Act & Assert
        Assert.Throws<ArgumentException>(() => controller.ConvertCurrency(amount, rate));
    }
}