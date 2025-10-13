using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    //private static readonly string[] Products = new[]
    //{
    //    "Sausage Roll", "Vegan Sausage Roll", "Steak Bake", "Yum Yum", "Pink Jammie"
    //};

    private readonly IDataAccess<Product> _productData;
    private readonly ILogger<ProductController> _logger;

    public ProductController(IDataAccess<Product> dataAccess, ILogger<ProductController> logger)
    {
        _productData = dataAccess;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Get(int pageStart = 0, int pageSize = 5, SupportedCurrencies convertTo = SupportedCurrencies.EUR)
    {
        var products = _productData.List(pageStart, pageSize).ToList();

        bool conversionSuccessful = true;

        foreach (var product in products)
        {
            if (!product.ConvertPrice(convertTo))
            {
                conversionSuccessful = false;
                _logger.LogWarning($"Currency conversion failed for {convertTo}, defaulting to GBP");
            }
        }

        if (!conversionSuccessful)
        {
            return BadRequest($"Conversion to {convertTo} is not supported, defaulting to GBP");
        }

        var productDtos = products.Select(p => new ProductDto
        {
            Name = p.Name,
            OriginalPriceInPounds = p.PriceInPounds,
            Price = p.ConversionPrice,
            Currency = p.ConversionCurrency
        });

        return Ok(productDtos);
    }

}