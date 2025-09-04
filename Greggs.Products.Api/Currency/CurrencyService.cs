using System.Collections.Generic;
using System;
namespace Greggs.Products.Api.Currency
{
    public class CurrencyService : ICurrencyService
    {

        public readonly Dictionary<string, decimal> _exchangeRates = new()
        {
            {"EUR", 1.11m },
        };

        public decimal Convert(decimal price, string currencyCode)
        {
            if (!_exchangeRates.ContainsKey(currencyCode))
            {
                throw new ArgumentException("Unsupported currency");
            }

            return Math.Round(price * _exchangeRates[currencyCode], 2);
        }
    }
}
