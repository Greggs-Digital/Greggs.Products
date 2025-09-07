using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace Greggs.Products.Api;

public class Program
{
    public static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
        
        builder.Services.AddScoped<IDataAccess<Product>, ProductAccess>();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder => { webBuilder.UseStartup<Startup>(); });



}