using Greggs.Products.Api.Enums;
using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.Interfaces;

public interface ICurrencyService
{
    decimal Convert(decimal value, Currency destination);
}