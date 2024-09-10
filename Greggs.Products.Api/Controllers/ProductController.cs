using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    private readonly IDataAccess<Product> _productAccess;
    private readonly CurrencyConverter _currencyConverter;

    public ProductController(ILogger<ProductController> logger, IDataAccess<Product> productAcces, CurrencyConverter currencyConverter)
    {
        _logger = logger;
        _productAccess = productAcces;
        _currencyConverter = currencyConverter;
    }

    [HttpGet("latest")]
    public IActionResult GetLatestProducts(int? pageStart = 0, int? pageSize = 5)
    {
        var products = _productAccess.List(pageStart, pageSize);

        return Ok(products);
    }

    [HttpGet("euro-prices")]
    public IActionResult GetProductsInEuros(int? pageStart = 0, int? pageSize = 5)
    {
        var products = _productAccess.List(pageStart,pageSize);

        var productDtos = products.Select(p => new ProductDto
        {
            Name = p.Name,
            PriceInPounds = Math.Round(p.PriceInPounds,2),
            PriceInEuros = Math.Round(_currencyConverter.ConvertGbpToEur(p.PriceInPounds),2),
        });

        return Ok(productDtos);
    }
}