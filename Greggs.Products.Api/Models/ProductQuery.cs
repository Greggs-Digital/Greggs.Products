/// <summary>
/// Represents query parameters for retrieving a paginated list of products.
/// </summary>
public class ProductQuery
{
    /// <summary>
    /// The start index for pagination, indicating which record to begin retrieving from.
    /// </summary>
    public int PageStart { get; set; } = 0;

    /// <summary>
    /// The number of products to return in the result set.
    /// </summary>
    public int PageSize { get; set; } = 5;

    /// <summary>
    /// Optional exchange rate to convert prices from GBP to another currency, e.g., 1 GBP = 1.11 EUR.
    /// </summary>
    public decimal? ExchangeRate { get; set; } = null;
}