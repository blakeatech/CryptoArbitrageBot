using CryptoArbitrageBot.Exchanges;
using CryptoArbitrageBot.Models;
using CryptoArbitrageBot.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

// Build configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(configuration)
    .CreateLogger();

try
{
    Log.Information("Starting Crypto Arbitrage Bot");

    var host = Host.CreateDefaultBuilder(args)
        .ConfigureServices((context, services) =>
        {
            // Register configuration
            services.Configure<ArbitrageSettings>(
                context.Configuration.GetSection("ArbitrageSettings"));

            // Register HttpClients with IHttpClientFactory
            services.AddHttpClient<IExchangeClient, BinanceClient>()
                .SetHandlerLifetime(TimeSpan.FromMinutes(5)); // Connection pooling

            services.AddHttpClient<IExchangeClient, CoinGeckoClient>()
                .SetHandlerLifetime(TimeSpan.FromMinutes(5));

            // Register services
            services.AddSingleton<ArbitrageService>();
            
            // Register background worker
            services.AddHostedService<ArbitrageWorker>();
        })
        .UseSerilog() // Use Serilog for logging
        .Build();

    await host.RunAsync();
    
    return 0;
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}
