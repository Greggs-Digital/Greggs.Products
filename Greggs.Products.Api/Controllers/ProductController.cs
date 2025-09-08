using System.Collections.Generic;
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
    private readonly IProductService _productService;
    private readonly ILogger<ProductController> _logger;

    public ProductController(ILogger<ProductController> logger, IProductService productService)
    {
        _logger = logger;
        _productService = productService;
    }

    [HttpGet]
    public IEnumerable<Product> Get(int pageStart = 0, int pageSize = 5)
    {
        var products = _productService.GetProducts(pageStart, pageSize);
        _logger.LogDebug("Returning list: {ProductList}", products);
        return products;
    }

    [HttpGet("euro")]
    public IEnumerable<Product> GetInEuros(int pageStart = 0, int pageSize = 5)
    {
        var products = _productService.GetProductsInEuros(pageStart, pageSize);
        _logger.LogDebug("Returning list in Euros: {ProductList}", products);
        return products;
    }
}
