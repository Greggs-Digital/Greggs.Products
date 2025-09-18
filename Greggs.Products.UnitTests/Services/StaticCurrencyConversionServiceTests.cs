using Greggs.Products.Api.Exceptions;
using Greggs.Products.Api.Services;
using Microsoft.Extensions.Logging;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace Greggs.Products.UnitTests.Services
{
    public class StaticCurrencyConversionServiceTests
    {

        [Fact]
        public async Task ConvertCurrencyAsync_GbpToEur_ReturnsExpectedValue()
        {
            //Arrange
            var mockLogger = new Mock<ILogger<StaticCurrencyConversionService>>();
            var service = new StaticCurrencyConversionService(mockLogger.Object);

            //Act
            var result = await service.ConvertCurrencyAsync(1m, "GBP", "EUR");

            //Assert
            Assert.Equal(1.11m, result);
        }

        [Fact]
        public async Task ConvertCurrencyAsync_EurToGbp_ReturnsExpectedValue()
        {
            //Arrange
            var mockLogger = new Mock<ILogger<StaticCurrencyConversionService>>();
            var service = new StaticCurrencyConversionService(mockLogger.Object);

            //Act
            var result = await service.ConvertCurrencyAsync(1.11m, "EUR", "GBP");

            //Assert
            Assert.Equal(1.00m, result);
        }

        [Fact]
        public async Task ConvertCurrencyAsync_GbpToGbp_ReturnsExpectedValue()
        {
            //Arrange
            var mockLogger = new Mock<ILogger<StaticCurrencyConversionService>>();
            var service = new StaticCurrencyConversionService(mockLogger.Object);

            //Act
            var result = await service.ConvertCurrencyAsync(1m, "GBP", "GBP");

            //Assert
            Assert.Equal(1.00m, result);
        }

        [Fact]
        public async Task ConvertCurrencyAsync_UnsupportedCurrency_ThrowsException()
        {
            //Arrange
            var mockLogger = new Mock<ILogger<StaticCurrencyConversionService>>();
            var service = new StaticCurrencyConversionService(mockLogger.Object);

            //Act & Assert
            await Assert.ThrowsAsync<CurrencyConversionNotSupportedException>(() =>
                service.ConvertCurrencyAsync(1m, "GBP", "FFF"));
        }

    }
}
