namespace Greggs.Products.Application.Abstractions.Types;

public interface IProduct
{
    string Name { get; init; }
    decimal Price { get; init; }
}
