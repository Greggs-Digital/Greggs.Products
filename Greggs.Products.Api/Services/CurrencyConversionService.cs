using System;
using System.Collections.Generic;

namespace Greggs.Products.Api.Services
{
    public class CurrencyConversionService : ICurrencyConversionService
    {
        private readonly Dictionary<string, decimal> _exchangeRates = new()
        {
            { "EUR", 1.11M }
        };

        public decimal ConvertCurrency(decimal amount, string currencyCode)
        {
            decimal rate = GetExchangeRate(currencyCode);
            return Math.Round(amount * rate, 2);
        }

        private decimal GetExchangeRate(string currencyCode)
        {
            if (_exchangeRates.TryGetValue(currencyCode.ToUpper(), out var rate))
            {
                return rate;
            }
            throw new NotSupportedException($"Currency '{currencyCode}' is not supported.");
        }
    }
}