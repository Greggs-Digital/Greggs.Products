namespace Greggs.Products.Infrastructure.Abstractions;

public interface ICurrencyExchangeService
{
    decimal GetExchangeRate(string fromCurrency, string toCurrency);
}
