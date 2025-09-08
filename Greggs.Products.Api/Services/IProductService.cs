namespace Greggs.Products.Api.Services
{
    using Greggs.Products.Api.Models;
    using System.Collections.Generic;

    public interface IProductService
    {
        IEnumerable<ProductDto> GetProducts(int? pageStart, int? pageSize, string? currency);
    }
}
