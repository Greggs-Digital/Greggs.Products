using Greggs.Products.Application.Abstractions.Types;

namespace Greggs.Products.Application.Abstractions.Interfaces
{
    public interface IProductService
    {
        IEnumerable<IProduct> GetLatestProducts(int? pageStart, int? pageSize);
        IEnumerable<IProduct> GetLatestProductsInEuros(int pageStart, int pageSize);
    }
}
