using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Greggs.Products.Api.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ILogger<ProductRepository> _logger;
        private readonly IDataAccess<Product> _productAccess;

        public ProductRepository(ILogger<ProductRepository> logger, IDataAccess<Product> productAccess)
        {
            _logger = logger;
            _productAccess = productAccess;
        }

        public async Task<IEnumerable<Product>> GetProductsAsync(int pageStart, int pageSize)
        {
            return await _productAccess.List(pageStart, pageSize);
        }
    }
}
