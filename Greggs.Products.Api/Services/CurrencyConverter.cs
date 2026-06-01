using System;

namespace Greggs.Products.Api.Services;

public interface ICurrencyConverter
{
    decimal ConvertToEuros(decimal priceInPounds);
}

public class CurrencyConverter : ICurrencyConverter
{
    private const decimal GbpToEurRate = 1.11m;

    public decimal ConvertToEuros(decimal priceInPounds)
    {
        return Math.Round(priceInPounds * GbpToEurRate, 2);
    }
}
