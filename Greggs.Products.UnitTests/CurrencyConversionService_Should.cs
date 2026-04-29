using Xunit;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;

namespace Greggs.Products.UnitTests;

public class CurrencyConversionService_Should
{
    private readonly CurrencyConversionService _service = new();

    [Theory]
    [InlineData(1.00, Currency.EUR, 1.11)]
    [InlineData(1.00, Currency.GBP, 1.00)]
    [InlineData(2.00, Currency.EUR, 2.22)]
    public void Convert_ReturnCorrectAmount(decimal amount, Currency currency, decimal expected)
    {
        var result = _service.Convert(amount, currency);
        Assert.Equal(expected, result);
    }
}
