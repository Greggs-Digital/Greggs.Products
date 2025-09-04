using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Currency;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.UnitTests.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;


namespace Greggs.Products.UnitTests;

public class ProductControllerTests
{

    private readonly ProductController _productController;
    private readonly List<Product> _products;
    private readonly Dictionary<string, decimal> _currencies;

    public ProductControllerTests()
    {
        _products = new()
        {
            new() { Name = "Sausage Roll", PriceInPounds = 1m },
            new() { Name = "Vegan Sausage Roll", PriceInPounds = 1.1m },
            new() { Name = "Steak Bake", PriceInPounds = 1.2m },
            new() { Name = "Yum Yum", PriceInPounds = 0.7m },
            new() { Name = "Pink Jammie", PriceInPounds = 0.5m },
            new() { Name = "Mexican Baguette", PriceInPounds = 2.1m },
            new() { Name = "Bacon Sandwich", PriceInPounds = 1.95m },
            new() { Name = "Coca Cola", PriceInPounds = 1.2m }
        };


        _currencies = new()
        {
            {"EUR", 1.11m },
        };

        IDataAccess<Product> mockProductAccess = new MockProductAccess(_products);

        ICurrencyService mockCurrencyService = new MockCurrencyService(_currencies);

        var mockLogger = NullLogger<ProductController>.Instance;

        _productController = new(mockLogger, mockProductAccess, mockCurrencyService);

    }

    [Fact]
    public void Return422OnUnsupportedCurrency()
    {
        ActionResult<IEnumerable<ProductDto>> actionResult = _productController.Get(0, 5, "garfdszgwg");

        ObjectResult objectResult = actionResult.Result as ObjectResult;

        int? expected = 422;

        int? actual = objectResult.StatusCode;

        Assert.Equal(expected, actual);
    }

   
    [Fact]
    public void ReturnExpectedProducts()
    {
        ActionResult<IEnumerable<ProductDto>> actionResult = _productController.Get(0, 5, "GBP");

        ObjectResult objectResult = actionResult.Result as ObjectResult;

        IEnumerable<ProductDto> objectResultValue = objectResult.Value as IEnumerable<ProductDto>;

        ProductDto[] products = objectResultValue.ToArray();

        string expected1 = _products[0].Name;
        string expected2 = _products[4].Name;

        string actual1 = products[0].Name;
        string actual2 = products[4].Name;  

        Assert.Equal(expected1, actual1);
        Assert.Equal(expected2, actual2);

    }
    [Fact]
    public void CorrectPriceInEuros()
    {

        ActionResult<IEnumerable<ProductDto>> actionResult = _productController.Get(0, 5, "EUR");

        ObjectResult objectResult = actionResult.Result as ObjectResult;

        IEnumerable<ProductDto> objectResultValue = objectResult.Value as IEnumerable<ProductDto>;

        ProductDto[] products = objectResultValue.ToArray();

        decimal expected = _products[0].PriceInPounds * _currencies["EUR"];

        decimal actual = products[0].Price;
        Assert.Equal(expected, actual);
    }
    
}