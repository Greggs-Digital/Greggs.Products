using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly IDataAccess<Product> _dataAccess;
        private readonly ICurrencyConverter _converter;

        public ProductService(IDataAccess<Product> dataAccess, ICurrencyConverter converter)
        {
            _dataAccess = dataAccess;
            _converter = converter;
        }

        public IEnumerable<ProductDto> GetProducts(int? pageStart, int? pageSize, string? currency)
        {
            // Pull from provided data access (pretend DB)
            var products = _dataAccess.List(pageStart, pageSize);

            var dtos = products.Select(p => new ProductDto
            {
                Name = p.Name,
                PriceGbp = p.PriceInPounds,
                PriceEur = null
            }).ToList();

            // Optional currency conversion (accept e.g. "EUR", case-insensitive)
            if (!string.IsNullOrWhiteSpace(currency) &&
                string.Equals(currency, "EUR", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var dto in dtos)
                {
                    var eur = _converter.Convert(dto.PriceGbp, "GBP", "EUR");
                    dto.PriceEur = Math.Round(eur, 2, MidpointRounding.AwayFromZero);
                }
            }

            return dtos;
        }
    }
}
