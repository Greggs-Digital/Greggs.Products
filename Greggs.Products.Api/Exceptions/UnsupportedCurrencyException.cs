using System;

namespace Greggs.Products.Api.Exceptions;

public class UnsupportedCurrencyException : Exception
{
    public string CurrencySymbol { get; }

    public UnsupportedCurrencyException(string currencySymbol)
    {
        CurrencySymbol = currencySymbol;
    }
}