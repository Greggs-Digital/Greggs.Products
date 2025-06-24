using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;
using Greggs.Products.Api.Currency;
using Greggs.Products.Api.Exceptions;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Queries;
using MediatR;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Greggs.Products.UnitTests;

public class GetInternationalProductsQueryHandlerTests
{
    private readonly ILogger<GetProductsQueryHandler> _mockLogger = Substitute.For<ILogger<GetProductsQueryHandler>>();
    private readonly IMediator _mockMediator = Substitute.For<IMediator>();
    private readonly ICurrencyConverter _mockCurrencyConverter = Substitute.For<ICurrencyConverter>();

    [Fact]
    public async Task ThrowsWhenUnknownCurrencyIsRequested()
    {
        _mockCurrencyConverter.IsRecognisedCurrencySymbolAsync(Arg.Any<string>()).Returns(Task.FromResult(false));

        var queryHandler = new GetInternationalProductsQueryHandler(_mockLogger, _mockMediator, _mockCurrencyConverter);

        var action = async () =>
            await queryHandler.Handle(new GetInternationalProductsQuery("EUR", 0, 1000), CancellationToken.None);

        await action.Should().ThrowAsync<UnsupportedCurrencyException>();
    }

    [Fact]
    public async Task ReturnsProductsInSupportedCurrencies()
    {
        var exampleProducts = new List<Product>()
        {
            new() { Name = "Example product", PriceInPounds = 42m }
        };
        _mockMediator.Send(Arg.Any<GetProductsQuery>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Product>>(exampleProducts));
        _mockCurrencyConverter.IsRecognisedCurrencySymbolAsync("EUR")
            .Returns(Task.FromResult(true));
        _mockCurrencyConverter.ConvertCurrencyAsync("EUR", Arg.Any<decimal>())
            .Returns(Task.FromResult(new InternationalPrice(42, "EUR")));

        var queryHandler = new GetInternationalProductsQueryHandler(_mockLogger, _mockMediator, _mockCurrencyConverter);

        var response =
            await queryHandler.Handle(new GetInternationalProductsQuery("EUR", 0, 1000), CancellationToken.None);

        response.Should().BeEquivalentTo(new []{
            new InternationalProduct("Example product", new InternationalPrice(42, "EUR"))});
    }
}