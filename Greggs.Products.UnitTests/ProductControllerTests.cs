using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;

namespace Greggs.Products.UnitTests
{
    public class ProductControllerTests
    {
        private readonly Mock<IProductService> _mockService;
        private readonly Mock<ILogger<ProductController>> _mockLogger;
        private readonly ProductController _controller;

        public ProductControllerTests()
        {
            _mockService = new Mock<IProductService>();
            _mockLogger = new Mock<ILogger<ProductController>>();
            _controller = new ProductController(_mockService.Object, _mockLogger.Object);
        }

        [Fact]
        public void Get_ReturnsOkWithPagedResult()
        {
            // Arrange
            var pagedResult = new PagedResult<ProductDto>
            {
                Items = new List<ProductDto>
                {
                    new ProductDto { Name = "Sausage Roll", PriceInPounds = 1.00m, PriceInEuros = 1.11m }
                },
                PageStart = 0,
                PageSize = 5,
                TotalCount = 1
            };

            _mockService.Setup(s => s.GetProducts(0, 5, "GBP")).Returns(pagedResult);

            // Act
            var result = _controller.Get(0, 5, "GBP");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(pagedResult, okResult.Value);
        }

        [Fact]
        public void GetById_ReturnsOk_WhenProductExists()
        {
            // Arrange
            var product = new ProductDto { Name = "Steak Bake", PriceInPounds = 1.20m, PriceInEuros = 1.33m };
            _mockService.Setup(s => s.GetById(1, "GBP")).Returns(product);

            // Act
            var result = _controller.GetById(1, "GBP");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(product, okResult.Value);
        }

        [Fact]
        public void GetById_ReturnsNotFound_WhenProductDoesNotExist()
        {
            _mockService.Setup(s => s.GetById(99, "GBP")).Returns((ProductDto)null);

            var result = _controller.GetById(99, "GBP");

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Create_ReturnsCreatedAtAction_WhenValid()
        {
            // Arrange
            var dto = new ProductCreateUpdateDto { Name = "Yum Yum", PriceInPounds = 0.70m };
            var created = new ProductDto { Name = "Yum Yum", PriceInPounds = 0.70m, PriceInEuros = 0.78m };

            _mockService.Setup(s => s.Create(dto, "GBP")).Returns(created);

            // Act
            var result = _controller.Create(dto, "GBP");

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(created, createdResult.Value);
        }

        [Fact]
        public void Update_ReturnsNoContent_WhenSuccessful()
        {
            var dto = new ProductCreateUpdateDto { Name = "Updated Roll", PriceInPounds = 1.50m };
            _mockService.Setup(s => s.Update(1, dto)).Returns(true);

            var result = _controller.Update(1, dto);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void Update_ReturnsNotFound_WhenProductMissing()
        {
            var dto = new ProductCreateUpdateDto { Name = "Missing Roll", PriceInPounds = 1.50m };
            _mockService.Setup(s => s.Update(99, dto)).Returns(false);

            var result = _controller.Update(99, dto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Delete_ReturnsNoContent_WhenSuccessful()
        {
            _mockService.Setup(s => s.Delete(1)).Returns(true);

            var result = _controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void Delete_ReturnsNotFound_WhenProductMissing()
        {
            _mockService.Setup(s => s.Delete(99)).Returns(false);

            var result = _controller.Delete(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Search_ReturnsOkWithPagedResult()
        {
            // Arrange
            var pagedResult = new PagedResult<ProductDto>
            {
                Items = new List<ProductDto>
                {
                    new ProductDto { Name = "Roll", PriceInPounds = 1.00m, PriceInEuros = 1.11m }
                },
                PageStart = 0,
                PageSize = 5,
                TotalCount = 1
            };

            _mockService.Setup(s => s.Search("roll", 1.00m, 2.00m, 0, 5, "EUR")).Returns(pagedResult);

            // Act
            var result = _controller.Search("roll", 1.00m, 2.00m, 0, 5, "EUR");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(pagedResult, okResult.Value);
        }
    }
}
