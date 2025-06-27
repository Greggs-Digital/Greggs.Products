namespace Greggs.Products.Api.Dtos;

public record ProductDto
{
    public string Name { get; init; }
    public decimal Price { get; init; }
    public string Currency { get; init; }
} 