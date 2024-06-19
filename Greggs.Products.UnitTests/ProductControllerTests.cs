using FakeItEasy;
using FluentAssertions;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.Data;
using Greggs.Products.Api.Interfaces;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using Xunit;

namespace Greggs.Products.UnitTests;

public class ProductControllerTests
{
    [Fact]
    public void EURProductsTest()
    {
        // arrange
        var fakeLogger = A.Fake<ILogger<ProductController>>();
        var fakeData = A.Fake<IDataAccess<Product>>();
        var fakeCurrencyService = A.Fake<ICurrencyService>();

        A.CallTo(() => fakeCurrencyService.Convert(1, Api.Enums.Currency.EUR)).Returns(1.11M);
        A.CallTo(() => fakeData.List(0, 5)).Returns(new List<Product>
        {
            new Product{Name ="Steak Bake", PriceInPounds=1}
        });

        var controller = new ProductController(fakeLogger, fakeData, fakeCurrencyService);

        // act
        var result = controller.Get(currency: Api.Enums.Currency.EUR) as OkObjectResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(200);
        result.Value.Should().NotBeNull();
        result.Value.Should().BeOfType<ProductModel[]>();
        (result.Value as ProductModel[]).Should().HaveCount(1);
        (result.Value as ProductModel[])[0].Price.Should().Be(1.11M);
    }

    [Fact]
    public void GBPProductsTest()
    {
        // arrange
        var fakeLogger = A.Fake<ILogger<ProductController>>();
        var fakeData = A.Fake<IDataAccess<Product>>();
        var fakeCurrencyService = A.Fake<ICurrencyService>();

        A.CallTo(() => fakeCurrencyService.Convert(1, Api.Enums.Currency.GBP)).Returns(1);
        A.CallTo(() => fakeData.List(0, 5)).Returns(new List<Product>
        {
            new Product{Name ="Steak Bake", PriceInPounds=1}
        });

        var controller = new ProductController(fakeLogger, fakeData, fakeCurrencyService);

        // act
        var result = controller.Get() as OkObjectResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(200);
        result.Value.Should().NotBeNull();
        result.Value.Should().BeOfType<ProductModel[]>();
        (result.Value as ProductModel[]).Should().HaveCount(1);
        (result.Value as ProductModel[])[0].Price.Should().Be(1);
    }

    [Fact]
    public void HasProductsTest()
    {
        // arrange
        var fakeLogger = A.Fake<ILogger<ProductController>>();
        var fakeData = A.Fake<IDataAccess<Product>>();
        var fakeCurrencyService = A.Fake<ICurrencyService>();

        A.CallTo(() => fakeData.List(0, 5)).Returns(new List<Product>
        {
            new Product{Name ="Steak Bake", PriceInPounds=1}
        });

        var controller = new ProductController(fakeLogger, fakeData, fakeCurrencyService);

        // act
        var result = controller.Get() as OkObjectResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(200);
        result.Value.Should().NotBeNull();
        result.Value.Should().BeOfType<ProductModel[]>();
        (result.Value as ProductModel[]).Should().HaveCount(1);
    }

    [Fact]
    public void NoProductsTest()
    {
        // arrange
        var fakeLogger = A.Fake<ILogger<ProductController>>();
        var fakeData = A.Fake<IDataAccess<Product>>();
        var fakeCurrencyService = A.Fake<ICurrencyService>();

        A.CallTo(() => fakeData.List(0, 5)).Returns(new List<Product>
        {
        });

        var controller = new ProductController(fakeLogger, fakeData, fakeCurrencyService);

        // act
        var result = controller.Get() as OkObjectResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(200);
        result.Value.Should().NotBeNull();
        result.Value.Should().BeOfType<ProductModel[]>();
        (result.Value as ProductModel[]).Should().BeEmpty();
    }

    [Fact]
    public void SkipProductsTest()
    {
        // arrange
        var fakeLogger = A.Fake<ILogger<ProductController>>();
        var fakeData = A.Fake<IDataAccess<Product>>();
        var fakeCurrencyService = A.Fake<ICurrencyService>();

        A.CallTo(() => fakeData.List(0, 5)).Returns(new List<Product>
        {
            new Product{Name ="Steak Bake", PriceInPounds=1},
            new Product{Name ="Cheese & Bunion Bake", PriceInPounds=1},
            new Product{Name ="Caramel Fudge Pasty", PriceInPounds=1},
            new Product{Name ="Spag Bol Bake", PriceInPounds=1},
            new Product{Name ="Chicken Shawarma Bake", PriceInPounds=2}
        });
        A.CallTo(() => fakeData.List(3, 2)).Returns(new List<Product>
        {
            new Product{Name ="Steak Bake", PriceInPounds=1},
            new Product{Name ="Cheese & Bunion Bake", PriceInPounds=1},
        });

        var controller = new ProductController(fakeLogger, fakeData, fakeCurrencyService);

        // act
        var result = controller.Get(pageStart: 3, pageSize: 2) as OkObjectResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(200);
        result.Value.Should().NotBeNull();
        result.Value.Should().BeOfType<ProductModel[]>();
        (result.Value as ProductModel[]).Should().HaveCount(2);
    }

    [Fact]
    public void TakeProductsTest()
    {
        // arrange
        var fakeLogger = A.Fake<ILogger<ProductController>>();
        var fakeData = A.Fake<IDataAccess<Product>>();
        var fakeCurrencyService = A.Fake<ICurrencyService>();

        A.CallTo(() => fakeData.List(0, 5)).Returns(new List<Product>
        {
            new Product{Name ="Steak Bake", PriceInPounds=1},
            new Product{Name ="Cheese & Bunion Bake", PriceInPounds=1},
            new Product{Name ="Caramel Fudge Pasty", PriceInPounds=1},
            new Product{Name ="Spag Bol Bake", PriceInPounds=1},
            new Product{Name ="Chicken Shawarma Bake", PriceInPounds=2}
        });
        A.CallTo(() => fakeData.List(0, 2)).Returns(new List<Product>
        {
            new Product{Name ="Steak Bake", PriceInPounds=1},
            new Product{Name ="Cheese & Bunion Bake", PriceInPounds=1},
        });

        var controller = new ProductController(fakeLogger, fakeData, fakeCurrencyService);

        // act
        var result = controller.Get(pageSize: 2) as OkObjectResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(200);
        result.Value.Should().NotBeNull();
        result.Value.Should().BeOfType<ProductModel[]>();
        (result.Value as ProductModel[]).Should().HaveCount(2);
    }
}