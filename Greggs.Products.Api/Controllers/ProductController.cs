using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{

    private readonly ILogger<ProductController> _logger;
    private readonly IDataAccess<Product> _productDataAccess;
        
    public ProductController(ILogger<ProductController> logger, IDataAccess<Product> productDataAccess)
    {
        _logger = logger;
        _productDataAccess = productDataAccess;
    }

    [HttpGet]
    public ActionResult<IEnumerable<ProductResponseDto>> Get(int pageStart = 0, int pageSize = 5)
    {
        pageStart = Math.Max(0, pageStart);
        if (pageSize <= 0 || pageSize > 500)
        {
            return BadRequest("pageSize must be between 1 and 500.");
        }
        var products = _productDataAccess.List(pageStart, pageSize);
        var responseProducts = products.Select(p => new ProductResponseDto
        {
            Name = p.Name,
            PriceInPounds = p.PriceInPounds,
            Price = p.PriceInPounds,
            Currency = "GBP"
        });
        return Ok(responseProducts);
    }
}