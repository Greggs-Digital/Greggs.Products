using System.Collections.Generic;
using System.Threading.Tasks;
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
    public async Task<IEnumerable<Product>> Get(int pageStart = 0, int pageSize = 5)
    {
        _logger.LogDebug($"Received {nameof(ProductController)}.{nameof(Get)} request");
        var response = await _mediator.Send(new GetProductsQuery(pageStart, pageSize));
        return response;
    }
}