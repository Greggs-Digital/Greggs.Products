using System.Collections.Generic;
using Greggs.Products.Api.Models;
using MediatR;

namespace Greggs.Products.Api.Queries;

public record struct GetInternationalProductsQuery(string CurrencySymbol, int PageStart, int PageSize)
    : IRequest<IEnumerable<InternationalProduct>>;