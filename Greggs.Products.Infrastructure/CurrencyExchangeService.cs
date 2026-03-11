namespace Greggs.Products.Infrastructure;

using Greggs.Products.Infrastructure.Abstractions;

/// <summary>
/// This is a mocked example service to get the latest currency exchange rate, I will return 1.1 for GBP to EUR as per the assignment but there could be a real implementation that calls an external api
/// </summary>
public class CurrencyExchangeService : ICurrencyExchangeService
{
    public decimal GetExchangeRate(string fromCurrency, string toCurrency)
    {
        return 1.1m;
    }
}
