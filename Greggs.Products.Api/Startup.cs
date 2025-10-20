using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Models;
using Carter;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Greggs.Products.Api;

public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();

        services.AddSwaggerGen();

        // Register the IDataAccess<Product> service with its implementation
        services.AddSingleton<IDataAccess<Product>, ProductAccess>();

        services.AddCarter();
        // "dotnet add package Carter --version 6.0.0"
        // Carter in .NET 6 does not work with Swagger, but minimal API endpoint tested locally with Postman.
        // If using .NET 7 or higher, could use Rate Limiting Middleware.
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseSwagger();
        app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Greggs Products API V1"); });

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapCarter();
        });
    }
}