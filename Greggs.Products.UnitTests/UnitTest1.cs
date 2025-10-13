using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Greggs.Products.UnitTests
{
    public class UnitTest1
    {
        [Fact]
        public void Get_ReturnsPagedProductsWithDefaultEURConversion()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Name = "Sausage Roll", PriceInPounds = 1.00m },
                new Product { Name = "Steak Bake", PriceInPounds = 1.20m },
                new Product { Name = "Vegan Sausage Roll", PriceInPounds = 1.10m }
            };

            var mockDataAccess = new Mock<IDataAccess<Product>>();
            mockDataAccess.Setup(m => m.List(0, 5)).Returns(products);

            var mockLogger = new Mock<ILogger<ProductController>>();

            var controller = new ProductController(mockDataAccess.Object, mockLogger.Object);

            // Act
            var actionResult = controller.Get(pageStart: 0, pageSize: 5, convertTo: SupportedCurrencies.EUR);

            // Assert
            var okResult = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(actionResult);
            var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);

            Assert.Equal(3, returnedProducts.Count());

            foreach (var dto in returnedProducts)
            {
                Assert.Equal("EUR", dto.Currency);
                // Check conversion: Price should be PriceInPounds * 1.11 rounded to 2 decimals
                var originalProduct = products.Single(p => p.Name == dto.Name);
                var expectedPrice = System.Math.Round(originalProduct.PriceInPounds * 1.11m, 2);
                Assert.Equal(expectedPrice, dto.Price);
                Assert.Equal(originalProduct.PriceInPounds, dto.OriginalPriceInPounds);
            }
        }

        [Fact]
        public void Get_ReturnsBadRequestForUnsupportedCurrency()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Name = "Sausage Roll", PriceInPounds = 1.00m }
            };

            var mockDataAccess = new Mock<IDataAccess<Product>>();
            mockDataAccess.Setup(m => m.List(0, 5)).Returns(products);

            var mockLogger = new Mock<ILogger<ProductController>>();

            var controller = new ProductController(mockDataAccess.Object, mockLogger.Object);

            // Using a currency not supported in your ConvertPrice method (e.g. USD)
            var unsupportedCurrency = SupportedCurrencies.USD;

            // Act
            var actionResult = controller.Get(pageStart: 0, pageSize: 5, convertTo: unsupportedCurrency);

            // Assert
            var badRequestResult = Assert.IsType<Microsoft.AspNetCore.Mvc.BadRequestObjectResult>(actionResult);
            var message = Assert.IsType<string>(badRequestResult.Value);
            Assert.Contains("Conversion to USD is not supported", message);

            // Also verify logger was called with a warning about conversion failure
            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Currency conversion failed for USD")),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }
    }
}
