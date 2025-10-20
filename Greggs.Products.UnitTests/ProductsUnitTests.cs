using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;
using Greggs.Products.Api.Models;
using System.Collections.Generic;
using FluentAssertions;

namespace Greggs.Products.UnitTests;

public class ProductsUnitTests
{
    // Run "dotnet add Greggs.Products.UnitTests reference Greggs.Products.Api" to add project reference to use Product class
    // Run "dotnet add Greggs.Products.UnitTests package FluentAssertions" to add FluentAssertions

    // Test both /Product (controller) and /Products (minimal api) endpoints
    [Theory]
    [InlineData("Product", 0, 5)]
    [InlineData("Product", 0, 7)]
    [InlineData("Product", 1, 3)]
    [InlineData("Products", 0, 5)]
    [InlineData("Products", 0, 7)]
    [InlineData("Products", 1, 3)]
    public async Task GetProducts_WithValidParameters_ShouldReturnValidResults(string endpointBase, int pageStart, int pageSize)
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };
        var response = await httpClient.GetAsync($"/{endpointBase}?pageStart={pageStart}&pageSize={pageSize}");

        response.IsSuccessStatusCode.Should().BeTrue("The endpoint should respond successfully");

        var json = await response.Content.ReadAsStringAsync();
        var items = JsonSerializer.Deserialize<List<Product>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        items.Should().NotBeNull("The response should contain a list of products");
        items.Should().HaveCount(pageSize, "The number of products returned should match the page size");
        items.Should().AllSatisfy(p => p.Name.Should().NotBeNullOrWhiteSpace(), "Each product should have a name");
    }

    [Theory]
    [InlineData("Product")]
    [InlineData("Products")]
    public async Task GetProducts_WithNoParameters_ShouldReturnValidResults(string endpointBase)
    {
        // Arrange
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5001")
        };

        // Act
        var response = await httpClient.GetAsync($"/{endpointBase}");
        response.IsSuccessStatusCode.Should().BeTrue("The endpoint should respond successfully");

        var json = await response.Content.ReadAsStringAsync();
        var items = JsonSerializer.Deserialize<List<Product>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Assert
        items.Should().NotBeNull("The response should contain a list of products");
        items.Should().AllSatisfy(p => p.Name.Should().NotBeNullOrWhiteSpace(), "Each product should have a name");
    }

    [Fact]
    public async Task GetProducts_WithInvalidPath_ShouldReturnUnsuccessfulStatus()
    {
        // Arrange
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5001")
        };

        // Act
        var response = await httpClient.GetAsync($"/InvalidPath");

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse("The endpoint should respond unsuccessfully");
    }

    [Theory]
    [InlineData("Product", 0, 1)]
    [InlineData("Product", 10, 5)]
    [InlineData("Product", 0, 100)]
    [InlineData("Product", int.MaxValue, 5)]
    [InlineData("Products", 0, 1)]
    [InlineData("Products", 10, 5)]
    [InlineData("Products", 0, 100)]
    [InlineData("Products", int.MaxValue, 5)]
    public async Task GetProducts_WithEdgeCases_ShouldBeHandledGracefully(string endpointBase, int pageStart, int pageSize)
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };
        var response = await httpClient.GetAsync($"/{endpointBase}?pageStart={pageStart}&pageSize={pageSize}");

        response.IsSuccessStatusCode.Should().BeTrue("The endpoint should respond successfully");

        var json = await response.Content.ReadAsStringAsync();
        var items = JsonSerializer.Deserialize<List<Product>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        items.Should().NotBeNull();
        items.Should().AllSatisfy(p => p.Name.Should().NotBeNullOrWhiteSpace());
    }

    [Theory]
    [InlineData("Product", "abc", "xyz")]
    [InlineData("Products", "abc", "xyz")]
    public async Task GetProducts_WithInvalidQueryParameters_ShouldReturnUnsuccessfulStatusCode(string endpointBase, string pageStart, string pageSize)
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };
        var response = await httpClient.GetAsync($"/{endpointBase}?pageStart={pageStart}&pageSize={pageSize}");

        response.IsSuccessStatusCode.Should().BeFalse("The endpoint should respond unsuccessfully");
    }

    [Theory]
    [InlineData("Product", 0, -5)]
    [InlineData("Product", -1, 1)]
    [InlineData("Product", 1, 0)]
    [InlineData("Product", -1, -5)]
    [InlineData("Products", 0, -5)]
    [InlineData("Products", -1, 1)]
    [InlineData("Products", 1, 0)]
    [InlineData("Products", -1, -5)]
    public async Task GetProducts_WithNegativeOrZeroValueQueryParameters_ShouldReturnUnsuccessfulStatusCode(string endpointBase, int pageStart, int pageSize)
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };
        var response = await httpClient.GetAsync($"/{endpointBase}?pageStart={pageStart}&pageSize={pageSize}");

        response.IsSuccessStatusCode.Should().BeFalse("The endpoint should respond unsuccessfully");
    }
}