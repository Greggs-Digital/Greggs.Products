// Services/ProductService.cs
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Helpers;
using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly IDataAccess<Product> _dataAccess;
        private readonly ICurrencyConverter _currencyConverter;

        public ProductService(IDataAccess<Product> dataAccess, ICurrencyConverter currencyConverter)
        {
            _dataAccess = dataAccess;
            _currencyConverter = currencyConverter;
        }

        public PagedResult<ProductDto> GetProducts(int pageStart, int pageSize, string currency = "GBP")
        {
            var products = _dataAccess.List(pageStart, pageSize) ?? Enumerable.Empty<Product>();
            var items = products.Select(p => MapToDto(p, currency)).ToList();
            return new PagedResult<ProductDto>
            {
                Items = items,
                PageStart = pageStart,
                PageSize = pageSize,
                TotalCount = _dataAccess.Count()
            };
        }

        public ProductDto GetById(int id, string currency = "GBP")
        {
            var product = _dataAccess.Get(id);
            return product == null ? null : MapToDto(product, currency);
        }

        public ProductDto Create(ProductCreateUpdateDto dto, string currency = "GBP")
        {
            var created = _dataAccess.Create(new Product
            {
                Name = dto.Name,
                PriceInPounds = dto.PriceInPounds,
                IsActive = true
            });
            return MapToDto(created, currency);
        }

        public bool Update(int id, ProductCreateUpdateDto dto)
        {
            var existing = _dataAccess.Get(id);
            if (existing == null) return false;

            existing.Name = dto.Name;
            existing.PriceInPounds = dto.PriceInPounds;
            return _dataAccess.Update(existing);
        }

        public bool Delete(int id) => _dataAccess.Delete(id);

        public PagedResult<ProductDto> Search(string name, decimal? minPrice, decimal? maxPrice, int pageStart, int pageSize, string currency = "GBP")
        {
            var results = _dataAccess.Search(name, minPrice, maxPrice, pageStart, pageSize) ?? Enumerable.Empty<Product>();
            var items = results.Select(p => MapToDto(p, currency)).ToList();
            return new PagedResult<ProductDto>
            {
                Items = items,
                PageStart = pageStart,
                PageSize = pageSize,
                TotalCount = _dataAccess.SearchCount(name, minPrice, maxPrice)
            };
        }

        private ProductDto MapToDto(Product p, string currency)
        {
            var eur = _currencyConverter.ConvertToEuros(p.PriceInPounds);
            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                PriceInPounds = p.PriceInPounds,
                PriceInEuros = currency.ToUpperInvariant() == "EUR" ? eur : eur // Return both for transparency; change if you want GBP-only
            };
        }
    }
}
