using System;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Services;

public class CurrencyConverter : ICurrencyConverter
{
    private readonly ILogger<CurrencyConverter> _logger;

    public CurrencyConverter(ILogger<CurrencyConverter> logger)
    {
        _logger = logger;
    }

    public decimal ConvertToEuros(decimal priceInPounds)
    {
        var result = Math.Round(priceInPounds * Constants.GbpToEurRate, 2);
        _logger.LogInformation("Converted {PriceInPounds} GBP to {PriceInEuros} EUR", priceInPounds, result);
        return result;
    }
}
