using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Greggs.Products.UnitTests
{
    public class UnitTest1
    {
        [Fact]
        public void Get_ShouldReturnPagedProducts_FromDataAccess()
        {
            // Arrange
            var mockDataAccess = new Mock<IDataAccess<Product>>();
            mockDataAccess.Setup(d => d.Get()).Returns(new List<Product>
            {
                new Product { Name = "Sausage Roll", PriceInPounds = 1.20m },
                new Product { Name = "Vegan Roll", PriceInPounds = 1.50m },
                new Product { Name = "Steak Bake", PriceInPounds = 2.00m }
            });

            var mockLogger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(mockLogger.Object, mockDataAccess.Object);

            // Act
            var result = controller.Get(0, 2).ToList();

            // Assert
            Assert.Equal(2, result.Count);  // paging works
            Assert.Equal("Sausage Roll", result[0].Name); // comes from repo
            Assert.Equal(1.20m * 1.11m, result[0].PriceInEuros, 2); // EUR conversion correct
        }

        [Fact]
        public void Get_ShouldSkipProducts_WhenPageStartIsSet()
        {
            // Arrange
            var mockDataAccess = new Mock<IDataAccess<Product>>();
            mockDataAccess.Setup(d => d.Get()).Returns(new List<Product>
            {
                new Product { Name = "Sausage Roll", PriceInPounds = 1.20m },
                new Product { Name = "Vegan Roll", PriceInPounds = 1.50m }
            });

            var mockLogger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(mockLogger.Object, mockDataAccess.Object);

            // Act
            var result = controller.Get(1, 1).ToList();

            // Assert
            Assert.Single(result);
            Assert.Equal("Vegan Roll", result.First().Name);
        }
    }
}
