using Greggs.Products.Infrastructure.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Greggs.Products.Infrastructure;

public static class DependencyInjectionExtensions
{
    public static void AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<ICurrencyExchangeService, CurrencyExchangeService>();
    }
}
