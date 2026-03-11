namespace Greggs.Products.Application;

using Greggs.Products.Application.Abstractions.Interfaces;
using Greggs.Products.Application.Services;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}
