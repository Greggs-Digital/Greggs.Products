using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Controllers;


[ApiController]
[Route("products")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    private readonly IProductService _productService;

    public ProductController(ILogger<ProductController> logger, IProductService productService)
    {
        _logger = logger;
        _productService = productService;
    }

    /// <summary>
    /// Gets a paginated list of products.
    /// </summary>
    /// <param name="pageStart">The index to start results from</param>
    /// <param name="pageSize">Max number of products to return.</param>
    /// <returns>A list of products.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> Get([FromQuery] ProductQuery query)
    {
        try
        {
            var products = await _productService.GetProductsAsync(query.PageStart, query.PageSize);
            return Ok(products);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving products.");
            return StatusCode(500, "An error occurred while processing your request.");
        }
    }
}
