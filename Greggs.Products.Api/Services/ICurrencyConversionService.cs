using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.Services;

public interface ICurrencyConversionService
{
    decimal Convert(decimal amount, Currency currencyCode);
}