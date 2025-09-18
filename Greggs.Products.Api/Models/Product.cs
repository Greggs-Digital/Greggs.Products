using System;

namespace Greggs.Products.Api.Models;

public class Product
{
    public string Name { get; set; }
    public decimal PriceInPounds { get; set; }

    public decimal PriceInEuros => Math.Round(PriceInPounds * 1.11m, 2); //for User Story 2
}