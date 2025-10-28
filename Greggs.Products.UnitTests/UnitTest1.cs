using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Greggs.Products.UnitTests;

/// <summary>
/// Unit tests for ProductController
/// Tests User Story 1: Data access layer integration
/// Tests User Story 2: Euro price conversion functionality
/// </summary>
/// 
/// <summary>
/// Unit Test Patttern 
/// - Mock
/// - Act 
/// - Result/Assert 
/// </summary>

public class ProductControllerTests
{
    private readonly Mock<ILogger<ProductController>> _mockLogger;
    private readonly Mock<IDataAccess<Product>> _mockDataAccess;

    public ProductControllerTests()
    {
        _mockLogger = new Mock<ILogger<ProductController>>();
        _mockDataAccess = new Mock<IDataAccess<Product>>();
    }

    [Fact]
    public void Get_ShouldReturnPagedProducts_FromDataAccess()
    {
        // Arrange - User Story 1: Test data access layer integration
        var testProducts = new List<Product>
        {
            new Product { Name = "Sausage Roll", PriceInPounds = 1.20m },
            new Product { Name = "Vegan Roll", PriceInPounds = 1.50m },
            new Product { Name = "Steak Bake", PriceInPounds = 2.00m }
        };

        _mockDataAccess.Setup(d => d.List(0, 2)).Returns(testProducts.Take(2).ToList());
        var controller = new ProductController(_mockLogger.Object, _mockDataAccess.Object);

        // Act
        var result = controller.Get(0, 2);
        var resultValue = result.Result as OkObjectResult;
        var products = resultValue?.Value as IEnumerable<Product>;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(resultValue);
        Assert.NotNull(products);

        var productList = products.ToList();
        Assert.Equal(2, productList.Count);  // paging works
        Assert.Equal("Sausage Roll", productList[0].Name); // comes from data access
        Assert.Equal(1.20m * 1.11m, productList[0].PriceInEuros, 2); // EUR conversion correct
    }

    [Fact]
    public void Get_ShouldSkipProducts_WhenPageStartIsSet()
    {
        // Arrange
        var testProducts = new List<Product>
        {
            new Product { Name = "Sausage Roll", PriceInPounds = 1.20m },
            new Product { Name = "Vegan Roll", PriceInPounds = 1.50m }
        };

        _mockDataAccess.Setup(d => d.List(1, 1)).Returns(testProducts.Skip(1).Take(1).ToList());
        var controller = new ProductController(_mockLogger.Object, _mockDataAccess.Object);

        // Act
        var result = controller.Get(1, 1);
        var resultValue = result.Result as OkObjectResult;
        var products = resultValue?.Value as IEnumerable<Product>;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(resultValue);
        Assert.NotNull(products);

        var productList = products.ToList();
        Assert.Single(productList);
        Assert.Equal("Vegan Roll", productList.First().Name);
    }

    [Fact]
    public void Get_ShouldReturnAllProducts_WhenPageSizeExceedsAvailableProducts()
    {
        // Arrange
        var testProducts = new List<Product>
        {
            new Product { Name = "Sausage Roll", PriceInPounds = 1.20m },
            new Product { Name = "Vegan Roll", PriceInPounds = 1.50m }
        };

        _mockDataAccess.Setup(d => d.List(0, 10)).Returns(testProducts);
        var controller = new ProductController(_mockLogger.Object, _mockDataAccess.Object);

        // Act
        var result = controller.Get(0, 10);
        var resultValue = result.Result as OkObjectResult;
        var products = resultValue?.Value as IEnumerable<Product>;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(resultValue);
        Assert.NotNull(products);

        var productList = products.ToList();
        Assert.Equal(2, productList.Count);
    }

    [Fact]
    public void Get_ShouldHandleNegativePageStart_BySettingToZero()
    {
        // Arrange
        var testProducts = new List<Product>
        {
            new Product { Name = "Sausage Roll", PriceInPounds = 1.20m }
        };

        _mockDataAccess.Setup(d => d.List(0, 5)).Returns(testProducts);
        var controller = new ProductController(_mockLogger.Object, _mockDataAccess.Object);

        // Act
        var result = controller.Get(-1, 5);
        var resultValue = result.Result as OkObjectResult;
        var products = resultValue?.Value as IEnumerable<Product>;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(resultValue);
        Assert.NotNull(products);

        var productList = products.ToList();
        Assert.Single(productList);
    }

    [Fact]
    public void Get_ShouldHandleZeroOrNegativePageSize_BySettingToDefault()
    {
        // Arrange
        var testProducts = new List<Product>
        {
            new Product { Name = "Sausage Roll", PriceInPounds = 1.20m },
            new Product { Name = "Vegan Roll", PriceInPounds = 1.50m },
            new Product { Name = "Steak Bake", PriceInPounds = 2.00m }
        };

        _mockDataAccess.Setup(d => d.List(0, 5)).Returns(testProducts);
        var controller = new ProductController(_mockLogger.Object, _mockDataAccess.Object);

        // Act
        var result = controller.Get(0, 0);
        var resultValue = result.Result as OkObjectResult;
        var products = resultValue?.Value as IEnumerable<Product>;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(resultValue);
        Assert.NotNull(products);

        var productList = products.ToList();
        Assert.Equal(3, productList.Count); // Should return all products when pageSize is 0
    }

    [Fact]
    public void Get_ShouldReturnCorrectEuroPrices_WithProperConversion()
    {
        // Arrange - User Story 2: Test Euro price conversion
        var testProducts = new List<Product>
        {
            new Product { Name = "Sausage Roll", PriceInPounds = 1.00m },
            new Product { Name = "Vegan Roll", PriceInPounds = 1.10m },
            new Product { Name = "Steak Bake", PriceInPounds = 2.00m }
        };

        _mockDataAccess.Setup(d => d.List(0, 3)).Returns(testProducts);
        var controller = new ProductController(_mockLogger.Object, _mockDataAccess.Object);

        // Act
        var result = controller.Get(0, 3);
        var resultValue = result.Result as OkObjectResult;
        var products = resultValue?.Value as IEnumerable<Product>;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(resultValue);
        Assert.NotNull(products);

        var productList = products.ToList();

        // Test Euro conversion with 1.11 rate
        Assert.Equal(1.11m, productList[0].PriceInEuros, 2); // 1.00 * 1.11
        Assert.Equal(1.22m, productList[1].PriceInEuros, 2); // 1.10 * 1.11
        Assert.Equal(2.22m, productList[2].PriceInEuros, 2); // 2.00 * 1.11
    }
}