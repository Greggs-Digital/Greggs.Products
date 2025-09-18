using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Greggs.Products.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly ILogger<ProductService> _logger;
        private readonly IProductRepository _productRepository;
        private readonly ICurrencyConversionService _currencyConversionService;

        public ProductService(ILogger<ProductService> logger, IProductRepository productRepository, ICurrencyConversionService currencyConversionService = null)
        {
            _logger = logger;
            _productRepository = productRepository;
            _currencyConversionService = currencyConversionService;
        }

        public async Task<IEnumerable<Product>> GetProductsAsync(int pageStart, int pageSize)
        {
            return await _productRepository.GetProductsAsync(pageStart, pageSize);
        }

        public async Task<IEnumerable<ProductWithCurrency>> GetProductsWithCurrencyAsync(int pageStart, int pageSize, string currency)
        {
            var products = await _productRepository.GetProductsAsync(pageStart, pageSize);

            var productsWithCurrency = new List<ProductWithCurrency>();

            foreach (var product in products)
            {
                decimal priceInCurrency;
                if (currency.Equals("GBP", StringComparison.OrdinalIgnoreCase))
                {
                    priceInCurrency = product.PriceInPounds;
                }
                else
                {
                    priceInCurrency = await _currencyConversionService.ConvertCurrencyAsync(product.PriceInPounds, "GBP", currency);
                }

                productsWithCurrency.Add(new ProductWithCurrency
                {
                    Name = product.Name,
                    Price = priceInCurrency,
                    Currency = currency
                });
            }

            return productsWithCurrency;
        }
    }
}
