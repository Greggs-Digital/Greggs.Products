using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Greggs.Products.UnitTests.Services
{
    public class MockProductAccess : IDataAccess<Product>
    {
        private static IEnumerable<Product> ProductDatabase;
        public MockProductAccess(IEnumerable<Product> products)
        {
            ProductDatabase = products;
        }

        public IEnumerable<Product> List(int? pageStart, int? pageSize)
        {
            var queryable = ProductDatabase.AsQueryable();

            if (pageStart.HasValue)
                queryable = queryable.Skip(pageStart.Value);

            if (pageSize.HasValue)
                queryable = queryable.Take(pageSize.Value);

            return queryable.ToList();
        }
    }
}
