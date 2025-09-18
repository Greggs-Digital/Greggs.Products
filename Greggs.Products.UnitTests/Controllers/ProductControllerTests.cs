using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Greggs.Products.UnitTests.Controllers
{
    public class ProductControllerTests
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

        private readonly List<ProductWithCurrency> _singleProductWithCurrency = new List<ProductWithCurrency>
        {
            new ProductWithCurrency { Name = "Sausage Roll", Price = 1m, Currency = "GBP" }
        };

        private readonly List<ProductWithCurrency> _productsWithCurrency = new List<ProductWithCurrency>
        {
            new ProductWithCurrency { Name = "Sausage Roll", Price = 1m, Currency = "GBP"  },
            new ProductWithCurrency { Name = "Vegan Sausage Roll", Price = 1.1m, Currency = "GBP"  },
            new ProductWithCurrency { Name = "Steak Bake", Price = 1.2m , Currency = "GBP"},
            new ProductWithCurrency { Name = "Yum Yum", Price = 0.7m, Currency = "GBP"  },
            new ProductWithCurrency { Name = "Pink Jammie", Price = 0.5m, Currency = "GBP"  }
        };

        [Fact]
        public async Task Get_ReturnsOkResult_WithProduct_WhenModelStateIsValid()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductController>>();
            var mockProductService = new Mock<IProductService>();

            mockProductService.Setup(s => s.GetProductsAsync(_pageStart, _pageSize)).ReturnsAsync(_singleProduct);

            var controller = new ProductController(mockLogger.Object, mockProductService.Object);
            var query = new ProductQuery { PageStart = _pageStart, PageSize = _pageSize };

            // Act
            var result = await controller.Get(query);

            // Assert
            mockProductService.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnProducts = Assert.IsAssignableFrom<IEnumerable<Product>>(okResult.Value);
            Assert.Single(returnProducts);
        }

        [Fact]
        public async Task Get_ReturnsOkResult_WithProducts_WhenModelStateIsValid()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductController>>();
            var mockProductService = new Mock<IProductService>();

            mockProductService.Setup(s => s.GetProductsAsync(_pageStart, _pageSize)).ReturnsAsync(_products);

            var controller = new ProductController(mockLogger.Object, mockProductService.Object);
            var query = new ProductQuery { PageStart = _pageStart, PageSize = _pageSize };

            // Act
            var result = await controller.Get(query);

            // Assert
            mockProductService.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnProducts = Assert.IsAssignableFrom<IEnumerable<Product>>(okResult.Value);
            Assert.Equal(_products.Count, returnProducts.Count());
        }

        [Fact]
        public async Task Get_ReturnsOkResult_WithEmptyList_WhenNoProductsExist()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductController>>();
            var mockProductService = new Mock<IProductService>();
            mockProductService.Setup(s => s.GetProductsAsync(_pageStart, _pageSize)).ReturnsAsync(new List<Product>());

            var controller = new ProductController(mockLogger.Object, mockProductService.Object);
            var query = new ProductQuery { PageStart = _pageStart, PageSize = _pageSize };

            // Act
            var result = await controller.Get(query);

            // Assert
            mockProductService.Verify(r => r.GetProductsAsync(_pageStart, _pageSize), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnProducts = Assert.IsAssignableFrom<IEnumerable<Product>>(okResult.Value);
            Assert.Empty(returnProducts);
        }

        [Fact]
        public async Task Get_Returns500_WhenServiceThrows()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductController>>();
            var mockProductService = new Mock<IProductService>();
            mockProductService.Setup(s => s.GetProductsAsync(It.IsAny<int>(), It.IsAny<int>()))
                .ThrowsAsync(new Exception("Exception"));

            var controller = new ProductController(mockLogger.Object, mockProductService.Object);
            var query = new ProductQuery { PageStart = _pageStart, PageSize = _pageSize };

            // Act
            var result = await controller.Get(query);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        [Fact]
        public async Task GetProductsWithCurrency_ReturnsOkResult_WithProduct_WhenModelStateIsValid()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductController>>();
            var mockProductService = new Mock<IProductService>();

            mockProductService.Setup(s => s.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "GBP")).ReturnsAsync(_singleProductWithCurrency);

            var controller = new ProductController(mockLogger.Object, mockProductService.Object);
            var query = new ProductQuery { PageStart = _pageStart, PageSize = _pageSize };

            // Act
            var result = await controller.GetProductsWithCurrency(query);

            // Assert
            mockProductService.Verify(r => r.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "GBP"), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnProducts = Assert.IsAssignableFrom<IEnumerable<ProductWithCurrency>>(okResult.Value);
            Assert.Single(returnProducts);
        }

        [Fact]
        public async Task GetProductsWithCurrency_ReturnsOkResult_WithProducts_WhenModelStateIsValid()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductController>>();
            var mockProductService = new Mock<IProductService>();

            mockProductService.Setup(s => s.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "GBP")).ReturnsAsync(_productsWithCurrency);

            var controller = new ProductController(mockLogger.Object, mockProductService.Object);
            var query = new ProductQuery { PageStart = _pageStart, PageSize = _pageSize };

            // Act
            var result = await controller.GetProductsWithCurrency(query);

            // Assert
            mockProductService.Verify(r => r.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "GBP"), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnProducts = Assert.IsAssignableFrom<IEnumerable<ProductWithCurrency>>(okResult.Value);
            Assert.Equal(_products.Count, returnProducts.Count());
        }

        [Fact]
        public async Task GetProductsWithCurrency_ReturnsOkResult_WithEmptyList_WhenNoProductsExistGBP()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductController>>();
            var mockProductService = new Mock<IProductService>();
            mockProductService.Setup(s => s.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "GBP")).ReturnsAsync(new List<ProductWithCurrency>());

            var controller = new ProductController(mockLogger.Object, mockProductService.Object);
            var query = new ProductQuery { PageStart = _pageStart, PageSize = _pageSize, Currency = "GBP" };

            // Act
            var result = await controller.GetProductsWithCurrency(query);

            // Assert
            mockProductService.Verify(r => r.GetProductsWithCurrencyAsync(_pageStart, _pageSize, "GBP"), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnProducts = Assert.IsAssignableFrom<IEnumerable<ProductWithCurrency>>(okResult.Value);
            Assert.Empty(returnProducts);
        }

        [Fact]
        public async Task GetProductsWithCurrency_Returns500_WhenServiceThrows()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ProductController>>();
            var mockProductService = new Mock<IProductService>();
            mockProductService.Setup(s => s.GetProductsWithCurrencyAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
                .ThrowsAsync(new Exception("Exception"));

            var controller = new ProductController(mockLogger.Object, mockProductService.Object);
            var query = new ProductQuery { PageStart = _pageStart, PageSize = _pageSize, Currency = "GBP" };

            // Act
            var result = await controller.GetProductsWithCurrency(query);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusResult.StatusCode);
        }
    }
}
