using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;
using Greggs.Products.Api.Models;
using System.Collections.Generic;
using FluentAssertions;

namespace Greggs.Products.UnitTests;

public class ProductsConvertedUnitTests
{
    // Run "dotnet add Greggs.Products.UnitTests reference Greggs.Products.Api" to add project reference to use Product class
    // Run "dotnet add Greggs.Products.UnitTests package FluentAssertions" to add FluentAssertions

    // Test both /Product (controller) and /Products (minimal api) endpoints
    [Theory]
    [InlineData("Product", 0, 5, 1.11)]
    [InlineData("Product", 0, 7, 0.8)]
    [InlineData("Product", 1, 3, 10)]
    [InlineData("Products", 0, 5, 1.11)]
    [InlineData("Products", 0, 7, 0.8)]
    [InlineData("Products", 1, 3, 10)]
    public async Task GetProductsConverted_WithValidParameters_ShouldReturnValidResults(string endpointBase, int pageStart, int pageSize, decimal exchangeRate)
    {
        // Arrange
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5001")
        };

        // Act
        var response = await httpClient.GetAsync($"/{endpointBase}?pageStart={pageStart}&pageSize={pageSize}&exchangeRate={exchangeRate}");
        response.IsSuccessStatusCode.Should().BeTrue("The endpoint should respond successfully");

        var json = await response.Content.ReadAsStringAsync();
        var items = JsonSerializer.Deserialize<List<ProductConverted>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Assert
        items.Should().NotBeNull("The response should contain a list of products");
        items.Should().HaveCount(pageSize, "The number of products returned should match the page size");
        items.Should().AllSatisfy(p => p.Name.Should().NotBeNullOrWhiteSpace(), "Each product should have a name");
    }

    [Theory]
    [InlineData("Product", 0, 5, 1.11)]
    [InlineData("Product", 0, 7, 0.8)]
    [InlineData("Product", 1, 3, 10)]
    [InlineData("Products", 0, 5, 1.11)]
    [InlineData("Products", 0, 7, 0.8)]
    [InlineData("Products", 1, 3, 10)]
    public async Task GetProductsConverted_WithValidParameters_ShouldReturnResultsConsistentWithProductsEndpoint(string endpointBase, int pageStart, int pageSize, decimal exchangeRate)
    {
        // Arrange
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5001")
        };

        // Act - get converted products
        var response = await httpClient.GetAsync($"/{endpointBase}?pageStart={pageStart}&pageSize={pageSize}&exchangeRate={exchangeRate}");
        response.IsSuccessStatusCode.Should().BeTrue("The endpoint should respond successfully");

        var json = await response.Content.ReadAsStringAsync();
        var convertedItems = JsonSerializer.Deserialize<List<ProductConverted>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Act - get original products
        var responseOriginal = await httpClient.GetAsync($"/Products?pageStart={pageStart}&pageSize={pageSize}");
        responseOriginal.IsSuccessStatusCode.Should().BeTrue("The original endpoint should respond successfully");

        var jsonOriginal = await responseOriginal.Content.ReadAsStringAsync();
        var originalItems = JsonSerializer.Deserialize<List<Product>>(jsonOriginal, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Assert
        convertedItems.Should().NotBeNull("The response should contain a list of converted products");
        originalItems.Should().NotBeNull("The original response should contain a list of products");
        convertedItems.Should().HaveCount(pageSize, "The number of converted products should match the page size");
        originalItems.Should().HaveCount(pageSize, "The number of original products should match the page size");

        for (int i = 0; i < pageSize; i++)
        {
            convertedItems[i].Name.Should().Be(originalItems[i].Name, $"Product names should match for index {i}");
            convertedItems[i].PriceConverted.Should().Be(Math.Round(originalItems[i].PriceInPounds * exchangeRate, 2), $"Product price should match conversion for index {i}");
        }
    }

    [Theory]
    [InlineData("Product")]
    [InlineData("Products")]
    public async Task GetProductsConverted_WithNoParameters_ShouldReturnValidResults(string endpointBase)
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
        var items = JsonSerializer.Deserialize<List<ProductConverted>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Assert
        items.Should().NotBeNull("The response should contain a list of products");
        items.Should().AllSatisfy(p => p.Name.Should().NotBeNullOrWhiteSpace(), "Each product should have a name");
    }

    [Fact]
    public async Task GetProductsConverted_WithInvalidPath_ShouldReturnUnsuccessfulStatus()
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
    [InlineData("Product", 0, 1, 1.11)]
    [InlineData("Product", 100, 5, 1.11)]
    [InlineData("Product", 0, 100, 1.11)]
    [InlineData("Product", int.MaxValue, 5, 1.11)]
    [InlineData("Product", 0, 5, 1000000000)]
    [InlineData("Product", 0, 5, 0.0001)]
    [InlineData("Products", 0, 1, 1.11)]
    [InlineData("Products", 100, 5, 1.11)]
    [InlineData("Products", 0, 100, 1.11)]
    [InlineData("Products", int.MaxValue, 5, 1.11)]
    [InlineData("Products", 0, 5, 0.0001)]
    public async Task GetProductsConverted_WithEdgeCases_ShouldBeHandledGracefully(string endpointBase, int pageStart, int pageSize, decimal exchangeRate)
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };

        var response = await httpClient.GetAsync($"/{endpointBase}?pageStart={pageStart}&pageSize={pageSize}&exchangeRate={exchangeRate}");
        response.IsSuccessStatusCode.Should().BeTrue("The endpoint should respond successfully");

        var json = await response.Content.ReadAsStringAsync();
        var items = JsonSerializer.Deserialize<List<ProductConverted>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        items.Should().NotBeNull();
        items.Should().AllSatisfy(p => p.Name.Should().NotBeNullOrWhiteSpace());
    }

    [Theory]
    [InlineData("Product", "abc", "xyz", "1.11")]
    [InlineData("Products", "abc", "xyz", "1.11")]
    public async Task GetProductsConverted_WithInvalidQueryParameters_ShouldReturnUnsuccessfulStatusCode(string endpointBase, string pageStart, string pageSize, string exchangeRate)
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };

        var response = await httpClient.GetAsync($"/{endpointBase}?pageStart={pageStart}&pageSize={pageSize}&exchangeRate={exchangeRate}");
        response.IsSuccessStatusCode.Should().BeFalse("The endpoint should respond unsuccessfully");
    }

    [Theory]
    [InlineData("Product", 0, -5, 1.11)]
    [InlineData("Product", -1, 1, 1)]
    [InlineData("Product", 1, 0, 1)]
    [InlineData("Product", -1, -5, 0.8)]
    [InlineData("Product", 1, 1, -1.11)]
    [InlineData("Product", 1, 1, 0)]
    [InlineData("Products", 0, -5, 1.11)]
    [InlineData("Products", -1, 1, 1)]
    [InlineData("Products", 1, 0, 1)]
    [InlineData("Products", -1, -5, 0.8)]
    [InlineData("Products", 1, 1, -1.11)]
    public async Task GetProductsConverted_WithNegativeOrZeroValueQueryParameters_ShouldReturnUnsuccessfulStatusCode(string endpointBase, int pageStart, int pageSize, decimal exchangeRate)
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };

        var response = await httpClient.GetAsync($"/{endpointBase}?pageStart={pageStart}&pageSize={pageSize}&exchangeRate={exchangeRate}");
        response.IsSuccessStatusCode.Should().BeFalse("The endpoint should respond unsuccessfully");
    }
}