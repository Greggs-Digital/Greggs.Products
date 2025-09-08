using System;

namespace Greggs.Products.Api.Services
{
    public class FixedRateConverter : ICurrencyConverter
    {
        private readonly decimal _gbpToEur;

        public FixedRateConverter(decimal gbpToEur = 1.11m)
        {
            _gbpToEur = gbpToEur;
        }

        public decimal Convert(decimal amount, string fromCurrency, string toCurrency)
        {
            if (string.Equals(fromCurrency, toCurrency, StringComparison.OrdinalIgnoreCase))
                return amount;

            if (fromCurrency?.ToUpperInvariant() == "GBP" && toCurrency?.ToUpperInvariant() == "EUR")
                return amount * _gbpToEur;

            throw new NotSupportedException($"Conversion {fromCurrency}->{toCurrency} is not supported.");
        }
    }
}
