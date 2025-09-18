using System.ComponentModel.DataAnnotations;

namespace Greggs.Products.Api.Models;
public class ProductQuery
{
    [Range(0, int.MaxValue)]
    public int PageStart { get; set; } = 0;

    [Range(1, int.MaxValue)]
    public int PageSize { get; set; } = 5;
}
