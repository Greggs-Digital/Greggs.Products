using Greggs.Products.Api.Enums;
using Greggs.Products.Api.Interfaces;

namespace Greggs.Products.Api.Services;

public class CurrencyService : ICurrencyService
{
    public decimal Convert(decimal value, Currency destination)
    {
        return value * (int)destination / 100;
    }
}