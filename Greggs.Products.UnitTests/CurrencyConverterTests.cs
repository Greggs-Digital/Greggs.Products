using Greggs.Products.Api.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;



namespace Greggs.Products.UnitTests
{
    public class CurrencyConverterTests
    {
        private readonly CurrencyConverter _converter;

        public CurrencyConverterTests()
        {
            _converter = new CurrencyConverter();
        }


        [Fact]
        public void ConvertGbpToEur_ShouldReturnCorrectEuroAmount_WhenGivenGbpValue()
        {
            //Arrage
            decimal priceInGbp = 10m;
            decimal expectedPriceInEur = 11.1m;

            //Act
            decimal priceInEur = _converter.ConvertGbpToEur(priceInGbp);

            //Assert
            Assert.Equal(expectedPriceInEur, priceInEur);
        }

        [Fact]
        public void ConvertGbpToEur_ShouldHaveZeroValue()
        {
            //Arrage
            decimal priceInGbp = 0m;
            decimal expectedPriceEur = 0m;

            //Act
            decimal priceInEur = _converter.ConvertGbpToEur(priceInGbp);

            //Assert
            Assert.Equal(expectedPriceEur, priceInEur);
        }

        [Fact]
        public void ConvertGbpToEur_ShouldHandleSmallDecimalValue()
        {
            //Arrage
            decimal priceInGbp = 0.01m;
            decimal expectedPriceInEur = 0.0111m;

            //Act
            decimal priceInEur = _converter.ConvertGbpToEur(priceInGbp);

           //Assert
           Assert.Equal(expectedPriceInEur, priceInEur);
        }

        [Fact]
        public void ConvertGbpToEur_ShouldReturnCorrectRoundedEuroAmount()
        {
            // Arrange
            decimal priceInGbp = 1.956m; // Sample price in GBP
            decimal expectedPriceInEur = 2.17m; // Expected result after conversion and rounding

            // Act
            decimal priceInEur = Math.Round(_converter.ConvertGbpToEur(priceInGbp), 2);

            // Assert
            Assert.Equal(expectedPriceInEur, priceInEur);
        }
    }
}
