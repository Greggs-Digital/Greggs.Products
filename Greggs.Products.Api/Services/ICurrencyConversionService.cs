namespace Greggs.Products.Api.Services
{
    public interface ICurrencyConversionService
    {
        decimal ConvertCurrency(decimal amount, string newCurrency);
    }
}