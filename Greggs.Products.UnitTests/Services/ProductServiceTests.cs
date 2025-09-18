using Greggs.Products.Api.Exceptions;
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
        public async Task GetProductsAsync_Throws_WhenRepositoryThrows()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();

            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ThrowsAsync(new Exception("Database error"));

            var service = new ProductService(mockLogger.Object, mockRepo.Object);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => service.GetProductsAsync(_pageStart, _pageSize));
        }


        [Fact]
        public async Task GetProductsWithCurrencyAsync_ReturnsProduct()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();
            var mockCurrencyService = new Mock<ICurrencyConversionService>();

            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ReturnsAsync(_singleProduct);

            var service = new ProductService(mockLogger.Object, mockRepo.Object, mockCurrencyService.Object);

            // Act
            var result = await service.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "GBP");

            // Assert
            mockRepo.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            mockCurrencyService.Verify(r => r.ConvertCurrencyAsync(.1m, "GBP", "GBP"), Times.Never);
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Contains(result, p => p.Name == "Sausage Roll" && p.Price == 1m && p.Currency == "GBP");
        }

        [Fact]
        public async Task GetProductsWithCurrencyAsync_ReturnsMultipleProducts()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();
            var mockCurrencyService = new Mock<ICurrencyConversionService>();

            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ReturnsAsync(_products);


            var service = new ProductService(mockLogger.Object, mockRepo.Object, mockCurrencyService.Object);

            // Act
            var result = await service.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "GBP");

            // Assert
            mockRepo.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            mockCurrencyService.Verify(r => r.ConvertCurrencyAsync(.1m, "GBP", "GBP"), Times.Never);
            Assert.Equal(_products.Count(), result.Count());
            Assert.Contains(result, p => p.Name == "Sausage Roll" && p.Price == 1m && p.Currency == "GBP");
            Assert.Contains(result, p => p.Name == "Vegan Sausage Roll" && p.Price == 1.1m && p.Currency == "GBP");
        }

        [Fact]
        public async Task GetProductsWithCurrencyAsync_ReturnsNoProducts()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();
            var mockCurrencyService = new Mock<ICurrencyConversionService>();


            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ReturnsAsync(new List<Product>());

            var service = new ProductService(mockLogger.Object, mockRepo.Object, mockCurrencyService.Object);

            // Act
            var result = await service.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "GBP");

            // Assert
            mockRepo.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            mockCurrencyService.Verify(r => r.ConvertCurrencyAsync(1m, "GBP", "GBP"), Times.Never);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetProductsWithCurrencyAsync_Throws_WhenRepositoryThrows()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();
            var mockCurrencyService = new Mock<ICurrencyConversionService>();

            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ThrowsAsync(new Exception("Database error"));

            var service = new ProductService(mockLogger.Object, mockRepo.Object, mockCurrencyService.Object);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => service.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "GBP"));
        }

        [Fact]
        public async Task GetProductsWithCurrencyAsync_ReturnsProductInEUR()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();
            var mockCurrencyService = new Mock<ICurrencyConversionService>();

            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ReturnsAsync(_singleProduct);

            mockCurrencyService.Setup(r => r.ConvertCurrencyAsync(1m, "GBP", "EUR"))
                .ReturnsAsync(1.11m);

            var service = new ProductService(mockLogger.Object, mockRepo.Object, mockCurrencyService.Object);

            // Act
            var result = await service.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "EUR");

            // Assert
            mockRepo.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            mockCurrencyService.Verify(r => r.ConvertCurrencyAsync(It.IsAny<decimal>(), "GBP", "EUR"), Times.Once);
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Contains(result, p => p.Name == "Sausage Roll" && p.Price == 1.11m && p.Currency == "EUR");
        }

        [Fact]
        public async Task GetProductsWithCurrencyAsync_ReturnsMultipleProductsInEUR()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();
            var mockCurrencyService = new Mock<ICurrencyConversionService>();

            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ReturnsAsync(_products);

            mockCurrencyService.Setup(r => r.ConvertCurrencyAsync(It.IsAny<decimal>(), "GBP", "EUR"))
           .ReturnsAsync(1.11m);

            var service = new ProductService(mockLogger.Object, mockRepo.Object, mockCurrencyService.Object);

            // Act
            var result = await service.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "EUR");

            // Assert
            mockRepo.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            mockCurrencyService.Verify(r => r.ConvertCurrencyAsync(It.IsAny<decimal>(), "GBP", "EUR"), Times.AtLeastOnce);
            Assert.Equal(_products.Count(), result.Count());
            Assert.Contains(result, p => p.Name == "Sausage Roll" && p.Price == 1.11m && p.Currency == "EUR");
            Assert.Contains(result, p => p.Name == "Vegan Sausage Roll" && p.Price == 1.11m && p.Currency == "EUR");
        }

        [Fact]
        public async Task GetProductsWithCurrencyAsync_ReturnsNoProductsInEUR()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();
            var mockCurrencyService = new Mock<ICurrencyConversionService>();


            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ReturnsAsync(new List<Product>());

            var service = new ProductService(mockLogger.Object, mockRepo.Object, mockCurrencyService.Object);

            // Act
            var result = await service.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "EUR");

            // Assert
            mockRepo.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            mockCurrencyService.Verify(r => r.ConvertCurrencyAsync(It.IsAny<decimal>(), "GBP", "EUR"), Times.Never);
            Assert.Empty(result);
        }


        [Fact]
        public async Task GetProductsWithCurrencyAsync_Throws_WhenCurrencyServiceThrows()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductService>>();
            var mockRepo = new Mock<IProductRepository>();
            var mockCurrencyService = new Mock<ICurrencyConversionService>();

            mockRepo.Setup(r => r.GetProductsAsync(_pageStart, _pageSize))
                .ReturnsAsync(_products);

            mockCurrencyService.Setup(r => r.ConvertCurrencyAsync(It.IsAny<decimal>(), "GBP", "EUR"))
                .ThrowsAsync(new CurrencyConversionNotSupportedException("Currency conversion not supported"));

            var service = new ProductService(mockLogger.Object, mockRepo.Object, mockCurrencyService.Object);

            // Act & Assert
            await Assert.ThrowsAsync<CurrencyConversionNotSupportedException>(() => service.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "EUR"));
        }
    }
}
