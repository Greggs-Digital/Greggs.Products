using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Greggs.Products.Api.Exceptions;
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
    /// Gets a paginated list of products with price in pounds.
    /// </summary>
    /// <param name="query">
    /// The query parameters for pagination:
    /// <list type="bullet">
    /// <item><description><c>PageStart</c>: The index to start results from.</description></item>
    /// <item><description><c>PageSize</c>: Max number of products to return.</description></item>
    /// </list>
    /// </param>
    /// <returns>A list of Products.</returns>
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

    /// <summary>
    /// Gets a paginated list of products with price in specifed currency.
    /// </summary>
    /// <param name="query">
    /// The query parameters for pagination and currency:
    /// <list type="bullet">
    /// <item><description><c>PageStart</c>: The index to start results from.</description></item>
    /// <item><description><c>PageSize</c>: Max number of products to return.</description></item>
    /// <item><description><c>Currency</c>: The 3-letter currency code (optional, defaults to "GBP").</description></item>
    /// </list>
    /// </param>
    /// <returns>A list of Products with currency.</returns>
    [HttpGet("/ProductsWithCurrency")]
    public async Task<ActionResult<IEnumerable<ProductWithCurrency>>> GetProductsWithCurrency([FromQuery] ProductQuery query)
    {
        try
        {
            var products = await _productService.GetProductsWithCurrencyAsync(query.PageStart, query.PageSize, query.Currency);
            return Ok(products);
        }
        catch (CurrencyConversionNotSupportedException ex)
        {
            _logger.LogError(ex, "An error occurred while converting currency");
            return StatusCode(400, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving products.");
            return StatusCode(500, "An error occurred while processing your request.");
        }
    }
}
