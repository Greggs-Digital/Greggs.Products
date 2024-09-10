using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using Xunit;

namespace Greggs.Products.UnitTests
{
    public class ProductsControllerTests
    {

        [Fact]
        public void GetLatestProducts_ShouldReturnProductsFromDataAccess()
        {
            // Arrange
            var mockProductAccess = new Mock<IDataAccess<Product>>();
            var mockCurrencyConverter = new Mock<CurrencyConverter>(); // Not needed for this test

            // Mock ILogger
            var mockLogger = new Mock<ILogger<ProductController>>();

            // Sample product list
            var products = new List<Product>
                {
                    new Product { Name = "Sausage Roll", PriceInPounds = 1m },
                    new Product { Name = "Steak Bake", PriceInPounds = 1.2m }
                };

            // Set up the mock to return the sample product list
            mockProductAccess.Setup(pa => pa.List(It.IsAny<int?>(), It.IsAny<int?>())).Returns(products);

            // Pass the mock logger, product access, and currency converter (even if not needed for this test)
            var controller = new ProductController(mockLogger.Object, mockProductAccess.Object, mockCurrencyConverter.Object);

            // Act
            var result = controller.GetLatestProducts();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedProducts = Assert.IsAssignableFrom<IEnumerable<Product>>(okResult.Value);

            Assert.Collection(returnedProducts,
                p => Assert.Equal("Sausage Roll", p.Name),
                p => Assert.Equal("Steak Bake", p.Name)
            );
        }

        [Fact]
        public void GetProductsInEuros_ShouldReturnProductsWithEuroPrices()
        {
            // Arrange
            var mockProductAccess = new Mock<IDataAccess<Product>>();
            var currencyConverter = new CurrencyConverter();

            // Mock ILogger
            var mockLogger = new Mock<ILogger<ProductController>>();

            // Sample product list
            var products = new List<Product>
            {
                new Product { Name = "Sausage Roll", PriceInPounds = 1m },
                new Product { Name = "Steak Bake", PriceInPounds = 1.2m }
            };

            // Mock the List method to return sample products
            mockProductAccess.Setup(pa => pa.List(It.IsAny<int?>(), It.IsAny<int?>())).Returns(products);

            // Instantiate ProductsController with the mocked ILogger, mockProductAccess, and currencyConverter
            var controller = new ProductController(mockLogger.Object, mockProductAccess.Object, currencyConverter);

            // Act
            var result = controller.GetProductsInEuros();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);

            // Verify the Euro conversion is correct
            Assert.Collection(returnedProducts,
                p =>
                {
                    Assert.Equal("Sausage Roll", p.Name);
                    Assert.Equal(1.11m, p.PriceInEuros); // 1 * 1.11 = 1.11
                },
                p =>
                {
                    Assert.Equal("Steak Bake", p.Name);
                    Assert.Equal(1.33m, p.PriceInEuros); // 1.2 * 1.11 = 1.33 Rounded
                });
        }

    }
}
