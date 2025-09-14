// Services/IProductService.cs
using System.Collections.Generic;
using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.Services
{
    public interface IProductService
    {
        PagedResult<ProductDto> GetProducts(int pageStart, int pageSize, string currency = "GBP");
        ProductDto GetById(int id, string currency = "GBP");
        ProductDto Create(ProductCreateUpdateDto dto, string currency = "GBP");
        bool Update(int id, ProductCreateUpdateDto dto);
        bool Delete(int id);
        PagedResult<ProductDto> Search(string name, decimal? minPrice, decimal? maxPrice, int pageStart, int pageSize, string currency = "GBP");
    }
}
