using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Queries;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Greggs.Products.UnitTests;

public class GetProductsQueryHandlerTests
{
    private readonly ILogger<GetProductsQueryHandler> _mockLogger = Substitute.For<ILogger<GetProductsQueryHandler>>();
    private readonly IDataAccess<Product> _mockDataAccess = Substitute.For<IDataAccess<Product>>();

    [Fact]
    public async Task ReturnsListOfProductsProvidedByDataAccessLayer()
    {
        var exampleProducts = new List<Product>()
        {
            new() { Name = "Example product", PriceInPounds = 42m },
            new() { Name = "Another product", PriceInPounds = 1.23m}
        };
        _mockDataAccess.List(Arg.Any<int>(), Arg.Any<int>()).Returns(exampleProducts);

        var queryHandler = new GetProductsQueryHandler(_mockLogger, _mockDataAccess);

        var response = await queryHandler.Handle(new GetProductsQuery(0, 1000), CancellationToken.None);

        response.Should().BeSameAs(exampleProducts);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(5, 6)]
    public async Task PassesQueryParametersToDataAccess(int pageStart, int pageSize)
    {
        var queryHandler = new GetProductsQueryHandler(_mockLogger, _mockDataAccess);

        _ = await queryHandler.Handle(new GetProductsQuery(pageStart, pageSize), CancellationToken.None);

        _mockDataAccess.Received().List(pageStart, pageSize);
    }
}