namespace Greggs.Products.Api.Services;

public interface ICurrencyConverter
{
    decimal ConvertToEuros(decimal priceInPounds);
}
