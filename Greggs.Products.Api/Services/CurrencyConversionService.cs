using System;
using System.Collections.Generic;
using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.Services;

public class CurrencyConversionService : ICurrencyConversionService
{
    private static readonly Dictionary<Currency, decimal> ExchangeRates = new()
    {
        { Currency.GBP, 1m },
        { Currency.EUR, 1.11m }
    };

    public decimal Convert(decimal priceInPounds, Currency currency)
    {
        return Math.Round(priceInPounds * ExchangeRates[currency], 2);
    }
}