using System;
using System.Collections.Generic;

namespace Greggs.Products.Api.Services;

public class CurrencyConverter : ICurrencyConverter
{
    private readonly Dictionary<string, decimal> _exchangeRates = new()
    {
        { "EUR", 1.11m },
        { "GBP", 1.00m }
    };

    public bool IsCurrencySupported(string currencyCode)
    {
        return _exchangeRates.ContainsKey(NormaliseCurrencyCode(currencyCode));
    }

    public decimal ConvertFromPounds(decimal amountInPounds, string targetCurrency)
    {
        var normalizedCurrency = NormaliseCurrencyCode(targetCurrency);
        if (! _exchangeRates.TryGetValue(normalizedCurrency, out var rate))
        {
            throw new ArgumentException($"Currency '{targetCurrency}' is not supported.");
        }
        return Math.Round(amountInPounds * rate, 2, MidpointRounding.AwayFromZero);
    }

    public string NormaliseCurrencyCode(string currencyCode)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
        {
            return "GBP";
        }
        return currencyCode.Trim().ToUpperInvariant();
    }
}