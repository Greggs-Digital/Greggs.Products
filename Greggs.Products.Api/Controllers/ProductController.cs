using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    private readonly IDataAccess<Product> _productAccess;
    private readonly ICurrencyConversionService _currencyConversionService;

    public ProductController(ILogger<ProductController> logger, IDataAccess<Product> productAccess, ICurrencyConversionService currencyConversionService)
    {
        _logger = logger;
        _productAccess = productAccess;
        _currencyConversionService = currencyConversionService;
    }

    [HttpGet]
    public IEnumerable<Product> Get(int pageStart = 0, int pageSize = 5)
    {
        return _productAccess.List(pageStart, pageSize);
    }

    [HttpGet("currency/eur")]
    public IEnumerable<ProductDto> GetInEuros(int pageStart = 0, int pageSize = 5)
    {
        return _productAccess.List(pageStart, pageSize).Select(p =>
        {
            return new ProductDto
            {
                Name = p.Name,
                PriceInPounds = p.PriceInPounds,
                PriceInEuros = _currencyConversionService.ConvertCurrency(p.PriceInPounds, "EUR")
            };
        });
    }
}