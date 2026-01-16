using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.Services
{
    public interface ICurrencyService
    {
        Product ApplyCurrencyConversions(Product product);
    }
}