using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductsService _productsService;
    private readonly ICurrencyConverter _currencyConverter;

    public ProductsController(IProductsService productsService, ICurrencyConverter currencyConverter)
    {
        _productsService = productsService;
        _currencyConverter = currencyConverter;
    }

    [HttpGet]
    public IEnumerable<Product> GetProducts(int pageStart = 0, int pageSize = 5)
    {
        return _productsService.GetProducts(pageStart, pageSize);
    }

    [HttpGet("inEuros")]
    public IEnumerable<ProductWithEuros> GetProductsInEuros(int pageStart = 0, int pageSize = 5)
    {
        return _productsService.GetProducts(pageStart, pageSize).Select(p => new ProductWithEuros
        {
            Id = p.Id,
            Name = p.Name,
            PriceInPounds = p.PriceInPounds,
            PriceInEuros = _currencyConverter.ConvertToEuros(p.PriceInPounds)
        });
    }
}