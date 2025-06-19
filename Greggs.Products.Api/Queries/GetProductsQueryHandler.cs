using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Queries;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, IEnumerable<Product>>
{
    private readonly ILogger<GetProductsQueryHandler> _logger;
    private readonly IDataAccess<Product> _dataAccess;

    public GetProductsQueryHandler(ILogger<GetProductsQueryHandler> logger, IDataAccess<Product>  dataAccess)
    {
        _logger = logger;
        _dataAccess = dataAccess;
    }

    public Task<IEnumerable<Product>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Handling {GetProductsQueryName}: Page={RequestPageStart}, PageSize={RequestPageSize}",
            nameof(GetProductsQuery), request.PageStart, request.PageSize);

        return Task.FromResult(_dataAccess.List(request.PageStart, request.PageSize));
    }
}