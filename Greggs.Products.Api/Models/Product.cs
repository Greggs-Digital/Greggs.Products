using System;

namespace Greggs.Products.Api.Models;

public class Product
{
    /// <summary>
    /// The name of the product
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The price of the product in British Pounds
    /// </summary>
    public decimal PriceInPounds { get; set; }

    /// <summary>
    /// The price of the product in Euros (converted from GBP using 1.11 exchange rate)
    /// Implements User Story 2: Euro pricing for European expansion
    /// </summary>
    public decimal PriceInEuros => Math.Round(PriceInPounds * 1.11m, 2);
}