namespace Greggs.Products.Api.Services;

public interface ICurrencyConverter
{
    bool IsCurrencySupported(string currencyCode);
    decimal ConvertFromPounds(decimal amountInPounds, string targetCurrency);
    string NormaliseCurrencyCode(string currencyCode);
}