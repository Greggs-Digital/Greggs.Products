using Greggs.Products.Api.Currency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Greggs.Products.UnitTests.Services
{
    public class MockCurrencyService : ICurrencyService
    {
        public Dictionary<string, decimal> _exchangeRates;

        public MockCurrencyService(Dictionary<string, decimal> exchangeRates)
        {
            _exchangeRates = exchangeRates;
        }

        public decimal Convert(decimal price, string currencyCode)
        {
            if (!_exchangeRates.ContainsKey(currencyCode))
            {
                throw new ArgumentException("Unsupported currency");
            }

            return price * _exchangeRates[currencyCode];
        }
    }
}
