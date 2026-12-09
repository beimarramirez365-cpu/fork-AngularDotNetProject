using System;
using System.Threading;
using AngularDotNetProject.Repository.Repository;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AngularDotNetProject.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILogger<Program>>();
                var dbContext = services.GetRequiredService<ApplicationDbContext>();

                const int maxRetries = 10;
                for (var attempt = 1; attempt <= maxRetries; attempt++)
                {
                    try
                    {
                        dbContext.Database.Migrate();
                        logger.LogInformation("Database migrations applied successfully.");
                        break;
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "Database migration attempt {Attempt}/{MaxRetries} failed.", attempt, maxRetries);
                        if (attempt == maxRetries)
                        {
                            throw;
                        }
                        Thread.Sleep(TimeSpan.FromSeconds(3));
                    }
                }
            }

            host.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    var urls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS");
                    if (string.IsNullOrWhiteSpace(urls))
                    {
                        webBuilder.UseUrls("http://localhost:5000", "https://localhost:5001", "http://0.0.0.0:5002");
                    }
                    webBuilder.UseStartup<Startup>();
                });
    }
}
