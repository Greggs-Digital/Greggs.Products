using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Greggs.Products.Api.DataAccess;

namespace Greggs.Products.Api.Controllers;

/// <summary>
/// Controller for managing Greggs products
/// Implements User Story 1: Uses data access layer instead of static random data
/// Implements User Story 2: Returns products with both GBP and EUR prices
/// </summary>
[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    private readonly IDataAccess<Product> _dataAccess;

    /// <summary>
    /// Initializes a new instance of the ProductController
    /// </summary>
    /// <param name="logger">Logger instance for logging</param>
    /// <param name="dataAccess">Data access layer for product operations</param>
    public ProductController(ILogger<ProductController> logger, IDataAccess<Product> dataAccess)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dataAccess = dataAccess ?? throw new ArgumentNullException(nameof(dataAccess));
    }

    /// <summary>
    /// Gets a paginated list of products with both GBP and EUR prices
    /// </summary>
    /// <param name="pageStart">Number of items to skip (default: 0)</param>
    /// <param name="pageSize">Number of items to return (default: 5)</param>
    /// <returns>Paginated list of products with prices in both GBP and EUR</returns>
    /// <response code="200">Returns the list of products successfully</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Product>), 200)]
    public ActionResult<IEnumerable<Product>> Get(int pageStart = 0, int pageSize = 5)
    {
        try
        {
            _logger.LogInformation("Getting products with pageStart: {PageStart}, pageSize: {PageSize}", pageStart, pageSize);

            // Validate input parameters
            if (pageStart < 0)
            {
                _logger.LogWarning("Invalid pageStart parameter: {PageStart}. Setting to 0.", pageStart);
                pageStart = 0;
            }

            if (pageSize <= 0)
            {
                _logger.LogWarning("Invalid pageSize parameter: {PageSize}. Setting to 5.", pageSize);
                pageSize = 5;
            }

            // User Story 1: Get products from data access layer instead of static random data
            // The data access layer already handles pagination
            var products = _dataAccess.List(pageStart, pageSize).ToList();

            _logger.LogInformation("Retrieved {Count} products", products.Count);
            
            // User Story 2: Products already have PriceInEuros property with 1.11 conversion rate
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting products");
            return StatusCode(500, "An error occurred while retrieving products");
        }
    }
}