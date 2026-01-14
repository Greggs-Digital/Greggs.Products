using System;
using Greggs.Products.Api.Services;
using Xunit;

namespace Greggs.Products.UnitTests.Services
{
    public class CurrencyConverterTests
    {
        private readonly CurrencyConverter _converter = new CurrencyConverter();

        [Fact]
        public void NormaliseCurrencyCode_LowercaseEur_ReturnsEUR()
        {
            Assert.Equal("EUR", _converter.NormaliseCurrencyCode("eur"));
        }

        [Fact]
        public void NormaliseCurrencyCode_MixedCaseAndSpaces_ReturnsEUR()
        {
            Assert.Equal("EUR", _converter.NormaliseCurrencyCode(" EuR "));
        }

        [Fact]
        public void NormaliseCurrencyCode_Null_DefaultsToGBP()
        {
            Assert.Equal("GBP", _converter.NormaliseCurrencyCode(null));
        }

        [Fact]
        public void NormaliseCurrencyCode_Whitespace_DefaultsToGBP()
        {
            Assert.Equal("GBP", _converter.NormaliseCurrencyCode(" "));
        }

        [Fact]
        public void IsCurrencySupported_EurLowercase_IsTrue()
        {
            Assert.True(_converter.IsCurrencySupported("eur"));
        }

        [Fact]
        public void IsCurrencySupported_Gbp_IsTrue()
        {
            Assert.True(_converter.IsCurrencySupported("GBP"));
        }

        [Fact]
        public void IsCurrencySupported_Abc_IsFalse()
        {
            Assert.False(_converter.IsCurrencySupported("ABC"));
        }

        [Fact]
        public void ConvertFromPounds_Gbp_ReturnsSameAmount()
        {
            Assert.Equal(10.00m, _converter.ConvertFromPounds(10.00m, "GBP"));
        }

        [Fact]
        public void ConvertFromPounds_Eur_UsesExchangeRate()
        {
            // 10.00 * 1.11 = 11.10
            Assert.Equal(11.10m, _converter.ConvertFromPounds(10.00m, "EUR"));
        }

        [Fact]
        public void ConvertFromPounds_RoundsTo2Dp_AwayFromZero()
        {
            // 1.005 -> 1.01 with AwayFromZero (GBP rate = 1.00)
            Assert.Equal(1.01m, _converter.ConvertFromPounds(1.005m, "GBP"));
        }

        [Fact]
        public void ConvertFromPounds_UnsupportedCurrency_Throws()
        {
            Assert.Throws<ArgumentException>(() => _converter.ConvertFromPounds(1.0m, "ABC"));
        }
    }
}
