namespace Greggs.Products.Api.Utilities
{
    public class CurrencyConverter
    {
        private const decimal GbpToEurRate = 1.11m;

        public decimal ConvertGbpToEur(decimal priceInGbp)
        {
            return priceInGbp * GbpToEurRate;
        }
    }
}
