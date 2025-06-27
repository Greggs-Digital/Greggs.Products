namespace Greggs.Products.Api.Services;

using System.Collections.Generic;
using Dtos;

public interface IProductService
{
    IEnumerable<ProductDto> GetProducts(string currency, int? pageStart, int? pageSize);
} 