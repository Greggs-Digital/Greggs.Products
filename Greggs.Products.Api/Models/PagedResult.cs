using System.Collections.Generic;

namespace Greggs.Products.Api.Models
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; }
        public int PageStart { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }
}
