using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Greggs.Products.Api;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Xunit;

namespace Greggs.Products.UnitTests.Controllers
{
    public class ProductEndpointIntegrationTests
    {
        private static HttpClient CreateClient()
        {
            var builder = new WebHostBuilder()
                .UseEnvironment("Development")
                .UseStartup<Startup>();

            var server = new TestServer(builder);
            return server.CreateClient();
        }

        [Fact]
        public async Task GetProduct_WithCurrencyEur_ReturnsOk_AndConvertedPrice()
        {
            using var client = CreateClient();
            var response = await client.GetAsync("/product?currency=eur&pageStart=0&pageSize=1");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            Assert.Equal(JsonValueKind.Array, doc.RootElement.ValueKind);
            Assert.True(doc.RootElement.GetArrayLength() >= 1);

            var first = doc.RootElement[0];

            // Check fields exist
            Assert.True(first.TryGetProperty("name", out var nameProp));
            Assert.True(first.TryGetProperty("priceInPounds", out var gbpProp));
            Assert.True(first.TryGetProperty("price", out var priceProp));
            Assert.True(first.TryGetProperty("currency", out var currencyProp));

            // Check currency is normalised
            Assert.Equal("EUR", currencyProp.GetString());

            // Check if conversion is correct EUR = GBP * 1.11 rounded to 2 decimal places
            var gbp = gbpProp.GetDecimal();
            var eur = priceProp.GetDecimal();
            var expected = System.Math.Round(gbp * 1.11m, 2, System.MidpointRounding.AwayFromZero);

            Assert.Equal(expected, eur);
            Assert.False(string.IsNullOrWhiteSpace(nameProp.GetString()));
        }


          [Fact]
        public async Task GetProduct_WithCurrencyGBP_ReturnsOk()
        {
            using var client = CreateClient();
            var response = await client.GetAsync("/product?currency=GBP&pageStart=0&pageSize=1");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            Assert.Equal(JsonValueKind.Array, doc.RootElement.ValueKind);
            var first = doc.RootElement[0];

            Assert.True(first.TryGetProperty("name", out var nameProp));
            Assert.True(first.TryGetProperty("priceInPounds", out var priceInPoundsProp));
            Assert.True(first.TryGetProperty("price", out var priceProp));
            Assert.True(first.TryGetProperty("currency", out var currencyProp));

            var gbp = priceInPoundsProp.GetDecimal();
            var price = priceProp.GetDecimal();

            Assert.Equal(gbp, price);
            Assert.False(string.IsNullOrWhiteSpace(nameProp.GetString()));
        }

        [Fact]
        public async Task GetProduct_UnsupportedCurrency_ReturnsBadRequest()
        {
            using var client = CreateClient();
            var response = await client.GetAsync("/product?currency=abc&pageStart=0&pageSize=1");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetProduct_InvalidPageSize_ReturnsBadRequest()
        {
            using var client = CreateClient();
            var response = await client.GetAsync("/product?pageSize=0");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
