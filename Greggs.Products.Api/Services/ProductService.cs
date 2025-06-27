using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Dtos;

namespace Greggs.Products.Api.Services;

public class ProductService : IProductService
{
    private const decimal PoundToEuroExchangeRate = 1.11m;

    private readonly IDataAccess<Product> _dataAccess;

    public ProductService(IDataAccess<Product> dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public IEnumerable<ProductDto> GetProducts(string currency, int? pageStart, int? pageSize)
    {
        currency = (currency ?? "GBP").Trim().ToUpperInvariant();
        if (currency != "GBP" && currency != "EUR")
        {
            throw new ArgumentException("Unsupported currency. Currently supported: GBP, EUR", nameof(currency));
        }

        var products = _dataAccess.List(pageStart, pageSize);

        return products.Select(p => new ProductDto
        {
            Name = p.Name,
            Currency = currency,
            Price = currency == "GBP"
                ? p.PriceInPounds
                : Math.Round(p.PriceInPounds * PoundToEuroExchangeRate, 2, MidpointRounding.AwayFromZero)
        });
    }
} 