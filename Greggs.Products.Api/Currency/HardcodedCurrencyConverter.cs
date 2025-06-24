using System.Collections.Generic;
using System.Threading.Tasks;
using Greggs.Products.Api.Exceptions;
using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.Currency;

// Other implementations of this interface could get the rates from the internet or wherever
public class HardcodedCurrencyConverter : ICurrencyConverter
{
    private static readonly Dictionary<string, decimal> SupportedCurrencies = new()
    {
        {"GBP", 1m},
        {"EUR", 1.11m}
    };

    public Task<InternationalPrice> ConvertCurrencyAsync(string currencySymbol, decimal priceInPounds)
    {
        if (!SupportedCurrencies.TryGetValue(currencySymbol, out var rate))
            throw new UnsupportedCurrencyException(currencySymbol);

        return Task.FromResult(new InternationalPrice(priceInPounds * rate, currencySymbol));
    }

    public Task<bool> IsRecognisedCurrencySymbolAsync(string currencySymbol)
    {
        return Task.FromResult(SupportedCurrencies.ContainsKey(currencySymbol));
    }
}