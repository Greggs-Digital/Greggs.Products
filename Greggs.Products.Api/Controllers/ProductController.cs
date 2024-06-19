using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Data;
using Greggs.Products.Api.Enums;
using Greggs.Products.Api.Interfaces;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    private readonly ICurrencyService currencyService;
    private readonly IDataAccess<Product> productDataAccess;

    public ProductController(ILogger<ProductController> logger, IDataAccess<Product> productDataAccess, ICurrencyService currencyService)
    {
        _logger = logger;
        this.productDataAccess = productDataAccess;
        this.currencyService = currencyService;
    }

    [HttpGet]
    public IActionResult Get(int pageStart = 0, int pageSize = 5, Currency currency = Currency.GBP)
    {
        var products = productDataAccess.List(pageStart, pageSize);

        if (!products.Any())
        {
            pageSize = 0;
            return Ok(Array.Empty<ProductModel>());
        }

        if (pageSize > products.Count())
            pageSize = products.Count();

        return Ok(products.Select(p => new ProductModel
        {
            Name = p.Name,
            Price = currencyService.Convert(p.PriceInPounds, currency),
        }).ToArray());
    }
}