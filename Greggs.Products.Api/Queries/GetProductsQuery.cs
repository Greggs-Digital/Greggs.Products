using System.Collections.Generic;
using Greggs.Products.Api.Models;
using MediatR;

namespace Greggs.Products.Api.Queries;

public record struct GetProductsQuery(int PageStart, int PageSize) : IRequest<IEnumerable<Product>>;