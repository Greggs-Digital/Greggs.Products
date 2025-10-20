using System;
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
    private readonly IDataAccess<Product> _productAccess;

    public ProductController(ILogger<ProductController> logger, IDataAccess<Product> productAccess)
    {
        _logger = logger;
        _productAccess = productAccess;
    }

    [HttpGet]
    public IActionResult Get([FromQuery] ProductQuery query)
    {
        int pageStart = query.PageStart;
        int pageSize = query.PageSize;
        decimal? exchangeRate = query.ExchangeRate;
        {
            _logger.LogDebug(
                "ProductController Get Enter. PageStart:{PageStart}, PageSize:{PageSize}, ExchangeRate:{ExchangeRate}",
                pageStart, pageSize, exchangeRate);

            try
            {
                // Validate pagination
                if (pageStart < 0 || pageSize <= 0)
                {
                    _logger.LogWarning(
                        "ProductController Get. Invalid pagination parameters. PageStart:{PageStart}, PageSize:{PageSize}",
                        pageStart, pageSize);
                    return BadRequest("pageStart must be >= 0 and pageSize must be > 0.");
                }

                // Retrieve base products
                var prodList = _productAccess.List(pageStart, pageSize).ToList();

                // If no exchangeRate specified, return base product list
                if (exchangeRate is null)
                {
                    _logger.LogDebug(
                        "ProductController Get. Returning unconverted product list. Count={Count}, PageStart={PageStart}, PageSize={PageSize}",
                        prodList.Count, pageStart, pageSize);

                    return Ok(prodList);
                }

                // Validate exchangeRate
                if (exchangeRate <= 0)
                {
                    _logger.LogWarning(
                        "ProductController Get. Invalid exchange rate parameter. ExchangeRate:{ExchangeRate}",
                        exchangeRate);
                    return BadRequest("exchangeRate must be greater than 0.");
                }

                // Apply conversion
                var prodListConverted = prodList.Select(p => new ProductConverted
                {
                    Name = p.Name,
                    PriceConverted = Math.Round(p.PriceInPounds * exchangeRate.Value, 2)
                }).ToList();

                _logger.LogDebug(
                    "ProductController Get Leave. Returning converted product list. Count={Count}, ExchangeRate={ExchangeRate}, PageStart={PageStart}, PageSize={PageSize}",
                    prodListConverted.Count, exchangeRate, pageStart, pageSize);

                return Ok(prodListConverted);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ProductController Get Exception. PageStart:{PageStart}, PageSize:{PageSize}, ExchangeRate:{ExchangeRate}",
                    pageStart, pageSize, exchangeRate);
                return Problem("An error occurred while processing the request.");
            }
        }
    }
}