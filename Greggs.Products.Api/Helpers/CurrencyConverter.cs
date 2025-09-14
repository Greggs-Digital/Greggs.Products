using System;

namespace Greggs.Products.Api.Helpers;

public class CurrencyConverter : ICurrencyConverter
{
    private const decimal GbpToEurRate = 1.11m;

    public decimal ConvertToEuros(decimal gbp)
    {
        return Math.Round(gbp * GbpToEurRate, 2);
    }
}