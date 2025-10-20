using System;
using System.Collections.Generic;
using System.Linq;
using Carter;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;

public class ProductsEndpoints : ICarterModule
{
    private readonly IDataAccess<Product> _productAccess;
    private readonly ILogger<ProductsEndpoints> _logger;
    public ProductsEndpoints(IDataAccess<Product> productAccess, ILogger<ProductsEndpoints> logger)
    {
        _productAccess = productAccess;
        _logger = logger;
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        // Note: Would use MapGroup, but only available from .NET 7

        app.MapGet("/Products", GetProducts)
           .WithName("GetProducts")
           .Produces<IEnumerable<Product>>(StatusCodes.Status200OK)
           .Produces(StatusCodes.Status400BadRequest)
           .Produces(StatusCodes.Status500InternalServerError);
    }

    /// <summary>
    /// Retrieves a paginated list of products with option to convert prices to another currency.
    /// </summary>
    /// <param name="pageStart">The start index for pagination.</param>
    /// <param name="pageSize">Number of products to return.</param>
    /// <param name="exchangeRate">The exchange rate to convert GBP to another currency e.g. 1 GBP: 1.11 EUR, where 1.11 is the given exchangeRate parameter.</param>
    /// <returns>List of Product objects with prices optionally converted to another currency.</returns>
    private IResult GetProducts(int pageStart = 0, int pageSize = 5, decimal exchangeRate = 0)
    {
        // Note: "[FromQuery] ProductQuery query" only available from .NET 7 with minimal APIs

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
                return Results.BadRequest("pageStart must be >= 0 and pageSize must be > 0.");
            }

            // Retrieve base products
            var prodList = _productAccess.List(pageStart, pageSize).ToList();

            // If no exchangeRate specified, return base product list
            if (exchangeRate == 0)
            {
                _logger.LogDebug(
                    "ProductController Get. Returning unconverted product list. Count={Count}, PageStart={PageStart}, PageSize={PageSize}",
                    prodList.Count, pageStart, pageSize);

                return Results.Ok(prodList);
            }

            // Validate exchangeRate
            if (exchangeRate <= 0)
            {
                _logger.LogWarning(
                    "ProductController Get. Invalid exchange rate parameter. ExchangeRate:{ExchangeRate}",
                    exchangeRate);
                return Results.BadRequest("exchangeRate must be greater than 0.");
            }

            // Apply conversion
            var prodListConverted = prodList.Select(p => new ProductConverted
            {
                Name = p.Name,
                PriceConverted = Math.Round(p.PriceInPounds * exchangeRate, 2)
            }).ToList();

            _logger.LogDebug(
                "ProductController Get Leave. Returning converted product list. Count={Count}, ExchangeRate={ExchangeRate}, PageStart={PageStart}, PageSize={PageSize}",
                prodListConverted.Count, exchangeRate, pageStart, pageSize);

            return Results.Ok(prodListConverted);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "ProductController Get Exception. PageStart:{PageStart}, PageSize:{PageSize}, ExchangeRate:{ExchangeRate}",
                pageStart, pageSize, exchangeRate);
            return Results.Problem("An error occurred while processing the request.");
        }
    }
}