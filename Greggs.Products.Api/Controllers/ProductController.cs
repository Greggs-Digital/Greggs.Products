using System.Collections.Generic;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Services;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    
    private readonly ILogger<ProductController> _logger;
    private readonly IDataAccess<Product> _productDataAccess;
    private readonly ICurrencyConversionService _currencyConversionService;
    
    public ProductController(ILogger<ProductController> logger, IDataAccess<Product>  productDataAccess, ICurrencyConversionService currencyConversionService)
    {
        _logger = logger;
        _productDataAccess = productDataAccess;
        _currencyConversionService = currencyConversionService;
    }

    [HttpGet]
    public List<ProductResponse> Get(int pageStart = 0, int pageSize = 5, Currency currency = Currency.GBP)
    {
        var products = _productDataAccess.List(pageStart, pageSize);
        var productResponses = new List<ProductResponse>();

        foreach (var product in products)
        {
            productResponses.Add(new ProductResponse
            {
                Name = product.Name,
                Price = _currencyConversionService.Convert(product.PriceInPounds, currency),
                Currency = currency.ToString()
            });
        }

        return productResponses;
    }
}