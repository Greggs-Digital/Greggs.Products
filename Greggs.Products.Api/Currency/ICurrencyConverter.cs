using System.Threading.Tasks;
using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.Currency;

public interface ICurrencyConverter
{
    public Task<InternationalPrice> ConvertCurrencyAsync(string currencySymbol, decimal priceInPounds);
    public Task<bool> IsRecognisedCurrencySymbolAsync(string currencySymbol);
}