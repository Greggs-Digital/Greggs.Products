using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{

    private readonly ILogger<ProductController> _logger;
    private readonly IDataAccess<Product> _productDataAccess;
    private readonly ICurrencyConverter _currencyConverter;
        
    public ProductController(ILogger<ProductController> logger, IDataAccess<Product> productDataAccess,ICurrencyConverter currencyConverter)
    {
        _logger = logger;
        _productDataAccess = productDataAccess;
        _currencyConverter = currencyConverter;
    }

    [HttpGet]
   public ActionResult<IEnumerable<ProductResponseDto>> Get(int pageStart = 0, int pageSize = 5, string currency = "GBP")
    {
        pageStart = Math.Max(0, pageStart);
        if (pageSize <= 0 || pageSize > 500)
        {
            return BadRequest("pageSize must be between 1 and 500.");
        }

        var normalisedCurrency = _currencyConverter.NormaliseCurrencyCode(currency);
        if (!_currencyConverter.IsCurrencySupported(normalisedCurrency))
        {
            _logger.LogWarning("Unsupported currency '{Currency}' requested", currency);
            return BadRequest($"Currency '{currency}' is not supported.");
        }

        var products = _productDataAccess.List(pageStart, pageSize);
        var responseProducts = products.Select(p => new ProductResponseDto
        {
            Name = p.Name,
            PriceInPounds = p.PriceInPounds,
            Price = _currencyConverter.ConvertFromPounds(p.PriceInPounds, normalisedCurrency),
            Currency = normalisedCurrency
        });
        return Ok(responseProducts);
    }
}