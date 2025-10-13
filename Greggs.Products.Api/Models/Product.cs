using System;
using System.Collections.Generic;

namespace Greggs.Products.Api.Models;

public class Product
{
    public string Name { get; set; }
    public decimal PriceInPounds { get; set; }
    public decimal ConversionPrice {  get; set; }
    public string ConversionCurrency { get; set; }

    private static readonly Dictionary<SupportedCurrencies, decimal> ConversionRates = new()
    {
        { SupportedCurrencies.GBP, 1m },
        { SupportedCurrencies.EUR,  1.11m }
    };

    public bool ConvertPrice(SupportedCurrencies targetCurrency)
    {
        if (!ConversionRates.TryGetValue(targetCurrency, out var conversionRate))
        {
            ConversionPrice = PriceInPounds;
            ConversionCurrency = SupportedCurrencies.GBP.ToString();
            return false;
        }

        ConversionPrice = Math.Round(PriceInPounds * conversionRate, 2);
        ConversionCurrency = targetCurrency.ToString();
        return true;
    }
}