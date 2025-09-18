using System.ComponentModel.DataAnnotations;

namespace Greggs.Products.Api.Models;
public class ProductQuery
{
    [Range(0, int.MaxValue)]
    public int PageStart { get; set; } = 0;

    [Range(1, int.MaxValue)]
    public int PageSize { get; set; } = 5;

    /// Optional currency code, defaults to "GBP".
    [StringLength(3, MinimumLength = 3, ErrorMessage = "Currency code must be exactly 3 letters.")]
    public string Currency { get; set; } = "GBP";
}
