using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;

namespace Greggs.Products.UnitTests
{
    public class ProductAccessTests
    {
        private readonly ProductAccess _productAccess;
         
        public ProductAccessTests() 
        {
            _productAccess = new ProductAccess();    
        }

        [Fact]
        public void Should_ReturnAllList_WhenNoPaginatioinProvided()
        {
            var products = _productAccess.List(null,null);
            Assert.Equal(8, products.Count()); 
        }

        [Fact]
        public void List_ShouldReturnPaginatedProduct_WhenPaginatonProvideded()
        {
            var products = _productAccess.List(0, 3);
            Assert.Equal(3, products.Count());
        }

        [Fact]
        public void List_ShouldSkipProducts_WhenPageSartProvided()
        {
            var products = _productAccess.List(1, 3);
            Assert.Equal("Vegan Sausage Roll", products.First().Name);
        }
    }
}
