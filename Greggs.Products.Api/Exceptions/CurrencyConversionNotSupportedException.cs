using System;

namespace Greggs.Products.Api.Exceptions
{
    public class CurrencyConversionNotSupportedException : Exception
    {
        public CurrencyConversionNotSupportedException() { }

        public CurrencyConversionNotSupportedException(string message) : base(message) { }

        public CurrencyConversionNotSupportedException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
