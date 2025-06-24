using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Greggs.Products.Api.Currency;
using Greggs.Products.Api.Exceptions;
using Greggs.Products.Api.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Queries;

public class GetInternationalProductsQueryHandler
    : IRequestHandler<GetInternationalProductsQuery, IEnumerable<InternationalProduct>>
{
    private readonly ILogger<GetProductsQueryHandler> _logger;
    private readonly IMediator _mediator;
    private readonly ICurrencyConverter _currencyConverter;

    public GetInternationalProductsQueryHandler(
        ILogger<GetProductsQueryHandler> logger,
        IMediator mediator,
        ICurrencyConverter currencyConverter)
    {
        _logger = logger;
        _mediator = mediator;
        _currencyConverter = currencyConverter;
    }

    public async Task<IEnumerable<InternationalProduct>> Handle(
        GetInternationalProductsQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Handling {GetProductsQueryName}: Currency={CurrencySymbol}, Page={RequestPageStart}, PageSize={RequestPageSize}",
            nameof(GetProductsQuery), request.CurrencySymbol, request.PageStart, request.PageSize);

        if (!await _currencyConverter.IsRecognisedCurrencySymbolAsync(request.CurrencySymbol))
        {
            throw new UnsupportedCurrencyException(request.CurrencySymbol);
        }

        var products = await _mediator.Send(
            new GetProductsQuery(request.PageStart, request.PageSize),
            cancellationToken);

        var convertedProducts = products.Select(async p =>
        {
            var internationalPrice =
                await _currencyConverter.ConvertCurrencyAsync(request.CurrencySymbol, p.PriceInPounds);
            return new InternationalProduct(Name: p.Name, Price: internationalPrice);
        });
        return await Task.WhenAll(convertedProducts);
    }
}