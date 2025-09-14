using System;

namespace Greggs.Products.Api.Helpers;

public interface ICurrencyConverter
{
    decimal ConvertToEuros(decimal gbp);
}