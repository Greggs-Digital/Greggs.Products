using FluentAssertions;
using Greggs.Products.Api.Services;
using System;
using Xunit;

namespace Greggs.Products.UnitTests;

public class CurrencyServiceTests
{
    [Theory]
    [InlineData(1, 1.11)]
    [InlineData(2, 2.22)]
    public void ConvertGBPtoEUR(decimal input, decimal expected)
    {
        // arrange
        var currencyService = new CurrencyService();

        decimal gbp = input;
        decimal eur = expected;

        // act
        decimal result = currencyService.Convert(gbp, Api.Enums.Currency.EUR);

        // assert
        result.Should().Be(eur);
    }
}