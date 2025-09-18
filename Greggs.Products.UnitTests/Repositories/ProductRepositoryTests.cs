using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Greggs.Products.Api.Repositories;
using Moq;
using Xunit;
using Microsoft.Extensions.Logging;
using System.Linq;
using Greggs.Products.Api.DataAccess;

namespace Greggs.Products.UnitTests.Repositories
{
    public class ProductRepositoryTests
    {
        //Variables to store default values
        private readonly int _pageStart = 0;
        private readonly int _pageSize = 5;

        private readonly List<Product> _singleProduct = new List<Product>
        {
            new Product { Name = "Sausage Roll", PriceInPounds = 1m }
        };

        private readonly List<Product> _products = new List<Product>
        {
            new Product { Name = "Sausage Roll", PriceInPounds = 1m },
            new Product { Name = "Vegan Sausage Roll", PriceInPounds = 1.1m },
            new Product { Name = "Steak Bake", PriceInPounds = 1.2m },
            new Product { Name = "Yum Yum", PriceInPounds = 0.7m },
            new Product { Name = "Pink Jammie", PriceInPounds = 0.5m }
        };

        [Fact]
        public async Task GetProductsAsync_ReturnsProduct()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductRepository>>();
            var mockProductAccess = new Mock<IDataAccess<Product>>();

            mockProductAccess.Setup(r => r.List(_pageStart, _pageSize))
                .ReturnsAsync(_singleProduct);

            var repo = new ProductRepository(mockLogger.Object, mockProductAccess.Object);

            // Act
            var result = await repo.GetProductsAsync(_pageStart, _pageSize);

            // Assert
            mockProductAccess.Verify(r => r.List(_pageStart, _pageSize), Times.Once);
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Contains(result, p => p.Name == "Sausage Roll" && p.PriceInPounds == 1m);
        }

        [Fact]
        public async Task GetProductsAsync_ReturnsMultipleProducts()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductRepository>>();
            var mockProductAccess = new Mock<IDataAccess<Product>>();

            mockProductAccess.Setup(r => r.List(_pageStart, _pageSize))
                .ReturnsAsync(_products);

            var repo = new ProductRepository(mockLogger.Object, mockProductAccess.Object);

            // Act
            var result = await repo.GetProductsAsync(_pageStart, _pageSize);

            // Assert
            mockProductAccess.Verify(r => r.List(_pageStart, _pageSize), Times.Once);
            Assert.Equal(_products.Count(), result.Count());
            Assert.Contains(result, p => p.Name == "Sausage Roll");
            Assert.Contains(result, p => p.Name == "Vegan Sausage Roll");
        }

        [Fact]
        public async Task GetProductsAsync_ReturnsNoProducts()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductRepository>>();
            var mockProductAccess = new Mock<IDataAccess<Product>>();

            mockProductAccess.Setup(r => r.List(_pageStart, _pageSize))
                .ReturnsAsync(new List<Product>());

            var repo = new ProductRepository(mockLogger.Object, mockProductAccess.Object);

            // Act
            var result = await repo.GetProductsAsync(_pageStart, _pageSize);

            // Assert
            mockProductAccess.Verify(r => r.List(_pageStart, _pageSize), Times.Once);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetProductsAsync_Throws_WhenRepositoryThrows()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductRepository>>();
            var mockProductAccess = new Mock<IDataAccess<Product>>();

            mockProductAccess.Setup(r => r.List(_pageStart, _pageSize))
                .ThrowsAsync(new Exception("Database error"));

            var repo = new ProductRepository(mockLogger.Object, mockProductAccess.Object);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => repo.GetProductsAsync(_pageStart, _pageSize));
        }
    }
}
