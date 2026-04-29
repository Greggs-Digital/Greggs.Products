using System.Collections.Generic;
using System.Linq;
using Xunit;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace Greggs.Products.UnitTests;

public class ProductController_Should
{
    private readonly ProductController _controller;

    public ProductController_Should()
    {
        var products = new List<Product>
        {
            new() { Name = "Sausage Roll", PriceInPounds = 1.00m },
            new() { Name = "Vegan Sausage Roll", PriceInPounds = 1.10m }
        };

        var dataAccessStub = new ProductDataAccessStub(products);
        var currencyServiceStub = new CurrencyConversionServiceStub();

        _controller = new ProductController(
            NullLogger<ProductController>.Instance, dataAccessStub, currencyServiceStub);
    }

    [Fact]
    public void Get_ShouldReturnProducts()
    {
        var result = _controller.Get();
        Assert.NotEmpty(result);
    }

    [Fact]
    public void Get_ShouldReturnSausageRoll()
    {
        var result = _controller.Get();
        Assert.Contains(result, p => p.Name == "Sausage Roll");
    }

    [Fact]
    public void Get_ShouldReturnCorrectNumberOfProducts()
    {
        var result = _controller.Get();
        Assert.Equal(2, result.Count());
    }

    private class ProductDataAccessStub : IDataAccess<Product>
    {
        private readonly IEnumerable<Product> _products;

        public ProductDataAccessStub(IEnumerable<Product> products)
        {
            _products = products;
        }

        public IEnumerable<Product> List(int? pageStart, int? pageSize)
        {
            return _products;
        }
    }

    private class CurrencyConversionServiceStub : ICurrencyConversionService
    {
        public decimal Convert(decimal amount, Currency currencyCode)
        {
            return amount;
        }
    }
}