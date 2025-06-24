using System.Threading.Tasks;
using AwesomeAssertions;
using Greggs.Products.Api.Currency;
using Greggs.Products.Api.Exceptions;
using Xunit;

namespace Greggs.Products.UnitTests;

public class HardcodedCurrencyConverterTests
{
    [Theory]
    [InlineData("GBP", true)]
    [InlineData("EUR", true)]
    [InlineData("USD", false)]
    [InlineData("RMB", false)]
    public async Task IsRecognisedCurrencySymbolAsyncReportsSupportedCurrencies(string currencySymbol, bool expected)
    {
        var hardcodedCurrencyConverter = new HardcodedCurrencyConverter();

        var isRecognised = await hardcodedCurrencyConverter.IsRecognisedCurrencySymbolAsync(currencySymbol);

        isRecognised.Should().Be(expected);
    }

    [Fact]
    public async Task ThrowsWhenConvertingUnsupportedCurrency()
    {
        var hardcodedCurrencyConverter = new HardcodedCurrencyConverter();

        var action = async () => await hardcodedCurrencyConverter.ConvertCurrencyAsync("Something", 50);

        await action.Should().ThrowAsync<UnsupportedCurrencyException>();
    }

    [Theory]
    [InlineData(0.9009009, 1)]
    [InlineData(1, 1.11)]
    public async Task HasTheRequiredHardcodedRateForEuros(decimal priceInPounds, decimal expectedPriceInEuros)
    {
        var hardcodedCurrencyConverter = new HardcodedCurrencyConverter();

        var actualPriceInEuros = await hardcodedCurrencyConverter.ConvertCurrencyAsync("EUR", priceInPounds);

        actualPriceInEuros.Price.Should().BeApproximately(expectedPriceInEuros, 1e-9m);
    }
}