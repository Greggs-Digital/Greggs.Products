namespace Greggs.Products.Api;

using Greggs.Products.Application;
using Greggs.Products.DataAccess;
using Greggs.Products.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

/// <summary>
/// I have moved the injection of the application services and data access to extension methods in their respective projects to keep this class clean and focused on the configuration of the API itself.
/// This allows the developer to build their own app by composing the program they desire from different libraries, it makes the libraries more reusable and customisable
/// </summary>
public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddInfrastructureServices();
        services.AddApplicationServices();
        services.AddDataAccess();
        services.AddControllers();
        services.AddSwaggerGen();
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

        app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
    }
}