using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Greggs.Products.UnitTests
{
    public class CurrencyServiceTests
    {
        [Fact] 
        public void CurrencyService_ApplyCurrencyConversions_ReturnsNull_WhenProductIsNull()
        {
            // Arrange
            var currencyService = new CurrencyService();
            // Act
            var result = currencyService.ApplyCurrencyConversions(null);
            // Assert
            Assert.Null(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(1.1)]
        [InlineData(0.99)]
        public void CurrencyService_ApplyCurrencyConversions_SetsPriceInEuros_Correctly(decimal priceInPounds)
        {
            // Arrange
            var currencyService = new CurrencyService();
            var product = new Product
            {
                Name = "Test Product",
                PriceInPounds = priceInPounds
            };

            var expectedPriceInEuros = Math.Round(priceInPounds * CurrencyService.PoundsToEurosRate, 2);
            // Act
            var result = currencyService.ApplyCurrencyConversions(product);
            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedPriceInEuros, result.PriceInEuros);
        }
    }
}
