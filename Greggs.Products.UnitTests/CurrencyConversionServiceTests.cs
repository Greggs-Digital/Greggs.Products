using Greggs.Products.Api.Services;
using System;
using Xunit;

namespace Greggs.Products.UnitTests;
public class CurrencyConversionServiceTests
{
    private readonly CurrencyConversionService _currencyConversionService;
    public CurrencyConversionServiceTests()
    {
        _currencyConversionService = new CurrencyConversionService();
    }

    [Fact]
    public void ConvertCurrency_ConvertsPoundsToEuros()
    {
        var amountInPounds = 1m;
        var expectedAmountInEuros = 1.11m;
        var result = _currencyConversionService.ConvertCurrency(amountInPounds, "EUR");
        Assert.Equal(expectedAmountInEuros, result);
    }

    [Fact]
    public void ConvertCurrency_RoundsToTwoDecimalPlaces()
    {
        var amountInPounds = 1.11m;
        var expectedAmountInEuros = 1.23m;
        var result = _currencyConversionService.ConvertCurrency(amountInPounds, "EUR");
        Assert.Equal(expectedAmountInEuros, result);
    }

    [Fact]
    public void ConvertCurrency_ThrowsNotSupportedException_ForUnsupportedCurrency()
    {
        var amountInPounds = 1m;
        Assert.Throws<NotSupportedException>(() => _currencyConversionService.ConvertCurrency(amountInPounds, "USD"));

    }

    [Fact]
    public void ConvertCurrency_IsCaseInsensitive_ForCurrencyCode()
    {
        var amountInPounds = 1m;
        var expectedAmountInEuros = 1.11m;

        var resultLowercase = _currencyConversionService.ConvertCurrency(amountInPounds, "eur");
        var resultMixedCase = _currencyConversionService.ConvertCurrency(amountInPounds, "EuR");

        Assert.Equal(expectedAmountInEuros, resultLowercase);
        Assert.Equal(expectedAmountInEuros, resultMixedCase);
    }
}
