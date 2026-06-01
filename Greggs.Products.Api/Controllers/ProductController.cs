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
    private readonly IDataAccess<Product> _dataAccess;
    private readonly ICurrencyConverter _currencyConverter;

    public ProductController(ILogger<ProductController> logger, IDataAccess<Product> dataAccess, ICurrencyConverter currencyConverter)
    {
        _logger = logger;
        _dataAccess = dataAccess;
        _currencyConverter = currencyConverter;
    }

    [HttpGet]
    public IEnumerable<Product> Get(int pageStart = 0, int pageSize = 5)
    {
        return _dataAccess.List(pageStart, pageSize);
    }

    [HttpGet("euros")]
    public IEnumerable<ProductWithEuros> GetInEuros(int pageStart = 0, int pageSize = 5)
    {
        return _dataAccess.List(pageStart, pageSize).Select(p => new ProductWithEuros
        {
            Name = p.Name,
            PriceInPounds = p.PriceInPounds,
            PriceInEuros = _currencyConverter.ConvertToEuros(p.PriceInPounds)
        });
    }
}