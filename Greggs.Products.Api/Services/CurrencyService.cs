using Greggs.Products.Api.Models;
using System;

namespace Greggs.Products.Api.Services
{
    public class CurrencyService : ICurrencyService
    {
        public const decimal PoundsToEurosRate = 1.11m; // Hardcoded exchange rate for exercise purposes
       
        public Product ApplyCurrencyConversions(Product product)
        {
            if (product == null)
            {
                return null;
            }

            product.PriceInEuros = ConvertPoundsToEuros(product.PriceInPounds);
            return product;
        }

        private static decimal ConvertPoundsToEuros(decimal pounds)
        {
            return Math.Round(pounds * PoundsToEurosRate, 2);
        }
    }
}
