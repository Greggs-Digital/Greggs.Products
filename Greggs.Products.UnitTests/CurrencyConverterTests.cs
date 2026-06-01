using Greggs.Products.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Greggs.Products.UnitTests;

public class CurrencyConverterTests
{
    private readonly CurrencyConverter _converter = new(NullLogger<CurrencyConverter>.Instance);

    [Theory]
    [InlineData(1.00, 1.11)]
    [InlineData(0.00, 0.00)]
    [InlineData(2.10, 2.33)]
    public void ConvertToEuros_ReturnsCorrectValue(decimal pounds, decimal expectedEuros)
    {
        var result = _converter.ConvertToEuros(pounds);
        Assert.Equal(expectedEuros, result);
    }

    [Fact]
    public void ConvertToEuros_RoundsToTwoDecimalPlaces()
    {
        var result = _converter.ConvertToEuros(1.95m);
        Assert.Equal(2.16m, result);
    }
}