namespace Greggs.Products.Api.Currency
{
    public interface ICurrencyService
    {
        decimal Convert(decimal price, string currencyCode);
    }
}
