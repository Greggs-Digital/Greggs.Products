namespace Greggs.Products.DataAccess;

using Greggs.Products.DataAccess.Abstractions;
using Greggs.Products.Domain.Models;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services)
    {
        services.AddScoped<IDataAccess<Product>, ProductAccess>();

        return services;
    }
}
