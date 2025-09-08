using System.Collections.Generic;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Greggs.Products.UnitTests.Controllers;

public class ProductControllerTests
{
    private readonly ILogger<ProductController> _logger = Substitute.For<
        ILogger<ProductController>
    >();
    private readonly IProductService _productService = Substitute.For<IProductService>();

    private readonly List<Product> _gbpProducts = new()
    {
        new Product() { Name = "Sausage Roll", PriceInPounds = 1.0m },
        new Product() { Name = "Steak Bake", PriceInPounds = 1.2m },
    };

    private readonly List<Product> _euroProducts = new()
    {
        new Product() { Name = "Sausage Roll", PriceInPounds = 1.11m },
        new Product() { Name = "Steak Bake", PriceInPounds = 1.33m },
    };

    [Fact]
    public void GetReturnsProductsFromService()
    {
        _productService.GetProducts(0, 5).Returns(_gbpProducts);

        var controller = new ProductController(_logger, _productService);

        var result = controller.Get();

        Assert.Equal(_gbpProducts, result);
        _productService.Received(1).GetProducts(0, 5);
    }

    [Fact]
    public void GetInEurosReturnsProductsWithConvertedPrices()
    {
        _productService.GetProductsInEuros(0, 5).Returns(_euroProducts);

        var controller = new ProductController(_logger, _productService);

        var result = controller.GetInEuros();

        Assert.Equal(_euroProducts, result);
        _productService.Received(1).GetProductsInEuros(0, 5);
    }
}
