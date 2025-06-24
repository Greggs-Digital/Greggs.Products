using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Greggs.Products.Api.Exceptions;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    private readonly IMediator _mediator;

    public ProductController(ILogger<ProductController> logger, IMediator mediator)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> Get(CancellationToken cancellationToken,
        int pageStart = 0, int pageSize = 5)
    {
        _logger.LogDebug("Received GET products request");
        var response = await _mediator.Send(new GetProductsQuery(pageStart, pageSize), cancellationToken);
        return Ok(response);
    }

    [HttpGet("{currency}")]
    public async Task<ActionResult<IEnumerable<InternationalProduct>>> Get(string currency,
        CancellationToken cancellationToken, int pageStart = 0, int pageSize = 5)
    {
        _logger.LogDebug("Received GET international products request");
        try
        {
            var response = await _mediator.Send(
                new GetInternationalProductsQuery(currency, pageStart, pageSize),
                cancellationToken);
            return Ok(response);
        }
        catch (UnsupportedCurrencyException)
        {
            _logger.LogError("Unsupported currency {currency} requested", currency);
            return NotFound();
        }
    }
}