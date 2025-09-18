using Greggs.Products.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Greggs.Products.Api.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProductsAsync(int pageStart, int pageSize);

        Task<IEnumerable<ProductWithCurrency>> GetProductsWithCurrencyAsync(int pageStart, int pageSize, string currency);
    }
}
