using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Repositories;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Greggs.Products.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly ILogger<ProductService> _logger;
        private readonly IProductRepository _productRepository;

        public ProductService(ILogger<ProductService> logger, IProductRepository productRepository) {
            _logger = logger;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetProductsAsync(int pageStart, int pageSize)
        {
            return await _productRepository.GetProductsAsync(pageStart, pageSize);
        }
    }
}
