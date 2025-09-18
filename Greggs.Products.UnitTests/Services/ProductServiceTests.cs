using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Repositories;
using Greggs.Products.Api.Services;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Greggs.Products.UnitTests.Services
{
    public class ProductServiceTests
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
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();

            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ReturnsAsync(_singleProduct);

            var service = new ProductService(mockLogger.Object, mockRepo.Object);

            // Act
            var result = await service.GetProductsAsync(_pageStart, _pageSize);

            // Assert
            mockRepo.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Contains(result, p => p.Name == "Sausage Roll" && p.PriceInPounds == 1m);
        }

        [Fact]
        public async Task GetProductsAsync_ReturnsMultipleProducts()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();

            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ReturnsAsync(_products);

            var service = new ProductService(mockLogger.Object, mockRepo.Object);

            // Act
            var result = await service.GetProductsAsync(_pageStart, _pageSize);

            // Assert
            mockRepo.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            Assert.Equal(_products.Count(), result.Count());
            Assert.Contains(result, p => p.Name == "Sausage Roll" && p.PriceInPounds == 1m);
            Assert.Contains(result, p => p.Name == "Vegan Sausage Roll" && p.PriceInPounds == 1.1m);
        }

        [Fact]
        public async Task GetProductsAsync_ReturnsNoProducts()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();

            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ReturnsAsync(new List<Product>());

            var service = new ProductService(mockLogger.Object, mockRepo.Object);

            // Act
            var result = await service.GetProductsAsync(_pageStart, _pageSize);

            // Assert
            mockRepo.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllProductsAsync_Throws_WhenRepositoryThrows()
        {
            // Arrange
            var mockRepo = new Mock<IProductRepository>();
            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ThrowsAsync(new Exception("Database error"));

            var mockLogger = new Mock<ILogger<ProductService>>();

            var service = new ProductService(mockLogger.Object, mockRepo.Object);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => service.GetProductsAsync(_pageStart, _pageSize));
        }
    }
}
