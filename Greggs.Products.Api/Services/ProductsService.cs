using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Services;

public class ProductsService : IProductsService
{
    private readonly ILogger<ProductsService> _logger;
    private readonly ProductDbContext _dbContext;

    public ProductsService(ILogger<ProductsService> logger, ProductDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    public IEnumerable<Product> GetProducts(int? pageStart, int? pageSize)
    {
        _logger.LogInformation("Retrieving products with pageStart={PageStart}, pageSize={PageSize}", pageStart, pageSize);

        var queryable = _dbContext.Products.AsQueryable();

        if (pageStart.HasValue)
            queryable = queryable.Skip(pageStart.Value);

        if (pageSize.HasValue)
            queryable = queryable.Take(pageSize.Value);

        var results = queryable.ToList();

        _logger.LogInformation("Retrieved {Count} products", results.Count);

        return results;
    }
}