using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Exceptions;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace Greggs.Products.UnitTests;

public class ProductControllerTests
{
    private readonly ILogger<ProductController> _mockLogger = Substitute.For<ILogger<ProductController>>();
    private readonly IMediator _mockMediator = Substitute.For<IMediator>();

    [Fact]
    public async Task Returns200ForProductList()
    {
        _mockMediator.Send(Arg.Any<GetProductsQuery>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Enumerable.Empty<Product>()));

        var controller = new ProductController(_mockLogger, _mockMediator);

        var response = await controller.Get(CancellationToken.None);

        response.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Returns200ForKnownCurrency()
    {
        _mockMediator.Send(Arg.Any<GetInternationalProductsQuery>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Enumerable.Empty<InternationalProduct>()));

        var controller = new ProductController(_mockLogger, _mockMediator);

        var response = await controller.Get("Example supported currency", CancellationToken.None);

        response.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Returns404ForUnknownCurrency()
    {
        _mockMediator.Send(Arg.Any<GetInternationalProductsQuery>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new UnsupportedCurrencyException("Example unsupported currency"));

        var controller = new ProductController(_mockLogger, _mockMediator);

        var response = await controller.Get("Example unsupported currency", CancellationToken.None);

        response.Result.Should().BeOfType<NotFoundResult>();
    }
}