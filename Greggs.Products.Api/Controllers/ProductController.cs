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
    private readonly ICurrencyService _currencyService;

    public ProductController(ILogger<ProductController> logger, IDataAccess<Product> productAccess, ICurrencyService currencyService)
    {
        _logger = logger;
        _productAccess = productAccess;
        _currencyService = currencyService;
    }

    [HttpGet]
    public IEnumerable<Product> Get(int pageStart = 0, int pageSize = 5)
    {
        var products = _productAccess.List(pageStart, pageSize);
        if (products != null)
        {
            products = products.Select(p => _currencyService.ApplyCurrencyConversions(p));
        }

        return products ?? Enumerable.Empty<Product>();
    }
}