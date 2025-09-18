using Greggs.Products.Api.Exceptions;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Greggs.Products.Api.Services
{
    public class StaticCurrencyConversionService : ICurrencyConversionService
    {
        private readonly ILogger<StaticCurrencyConversionService> _logger;

        public StaticCurrencyConversionService(ILogger<StaticCurrencyConversionService> logger)
        {
            _logger = logger;
        }

        public Task<decimal> ConvertCurrencyAsync(decimal amount, string fromCurrency, string toCurrency)
        {
            return (fromCurrency, toCurrency) switch
            {
                ("GBP", "EUR") => Task.FromResult(Math.Round(amount * 1.11m, 2)),
                ("EUR", "GBP") => Task.FromResult(Math.Round(amount / 1.11m, 2)),
                var (f, t) when f == t => Task.FromResult(Math.Round(amount, 2)),
                _ => throw new CurrencyConversionNotSupportedException($"Conversion from {fromCurrency} to {toCurrency} is not supported.")
            };
        }
    }
}
