using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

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
    public IEnumerable<Product> Get(int pageStart = 0, int pageSize = 5)
    {
        
        var products = _productAccess.List.ToList();
    
        //Assumption here is exchange rate is fixed as part of this exercice as per ac. 
        //A longterm implementation could be to call out to an external or internal api daily that gets the latest daily exchange rate.    decimal gbpToEuroRate = 1.1m; //static euro exchange rate
        decimal gbpToEuroRate = 1.1m; //static euro exchange rate
        decimal rate = gbpToEuroRate;

        if (pageSize > products.Count)
            pageSize = products.Count;

       // return Enumerable.Range(1, pageSize).Select(index => new Product
        return products
        .Skip(pageStart)
        .Take(pageSize)
        .Select(p => new Product
        {
            PriceInPounds = p.PriceInPounds,
            Name = p.Name,
            PriceInEuros = ConvertCurrency(p.PriceInPounds, rate),
        })
            .ToArray();
    }


    public decimal ConvertCurrency(decimal amount, decimal exchangeRate)
    {
        if (amount <= 0 || exchangeRate <= 0)
        {
            throw new ArgumentException("Amount and exchange rate must be greater than zero.");
        }

        Trace.WriteLine($"Converting {amount} at a rate of {exchangeRate}");
        decimal convertedAmount = Math.Round(amount * exchangeRate, 2);
        Trace.WriteLine($"The converted amount is: {convertedAmount}");

        return convertedAmount;
    }
    
}