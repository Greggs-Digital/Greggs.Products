using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Currency;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly IDataAccess<Product> _productAccess;

    private readonly ICurrencyService _currencyService;

    private readonly ILogger<ProductController> _logger;

    public ProductController(ILogger<ProductController> logger, IDataAccess<Product> productAccess, ICurrencyService currencyService)
    {
        _logger = logger;

        _productAccess = productAccess;

        _currencyService = currencyService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<ProductDto>> Get(int pageStart = 0, int pageSize = 5, string currency = "GBP")
    {
        ProductDto[] products;
        try
        {
            products = _productAccess.List(pageStart, pageSize).Select(product => new ProductDto
            {
                Name = product.Name,
                Price = currency == "GBP" ? product.PriceInPounds : _currencyService.Convert(product.PriceInPounds, currency),
                Currency = currency
            }).ToArray();
        } catch (ArgumentException ex)
        {
            return StatusCode(422, new { error = ex.Message });
        } catch (Exception)
        {
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
        return Ok(products);
    }
}