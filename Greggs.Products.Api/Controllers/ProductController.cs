using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ICurrencyConverter _currencyConverter;

    public ProductController(IProductService productService, ICurrencyConverter currencyConverter)
    {
        _productService = productService;
        _currencyConverter = currencyConverter;
    }

    [HttpGet]
    public IEnumerable<Product> Get(int pageStart = 0, int pageSize = 5)
    {
        return _productService.GetProducts(pageStart, pageSize);
    }

    [HttpGet("euros")]
    public IEnumerable<ProductWithEuros> GetInEuros(int pageStart = 0, int pageSize = 5)
    {
        return _productService.GetProducts(pageStart, pageSize).Select(p => new ProductWithEuros
        {
            Id = p.Id,
            Name = p.Name,
            PriceInPounds = p.PriceInPounds,
            PriceInEuros = _currencyConverter.ConvertToEuros(p.PriceInPounds)
        });
    }
}