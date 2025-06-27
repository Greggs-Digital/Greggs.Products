namespace Greggs.Products.Api.Services;

using System.Collections.Generic;
using Greggs.Products.Api.Dtos;

public interface IProductService
{
    IEnumerable<ProductDto> GetProducts(string currency, int? pageStart, int? pageSize);
} 