using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System;
using AppDesignMarketSimulator2.Client.Models;
using AppDesignMarketSimulator2.Client.Services;

namespace AppDesignMarketSimulator2.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            // Register the root component so the WebAssembly host will attach and enable interactivity
            builder.RootComponents.Add<App>("#app");

            // Register MarketEngine as singleton so state persists across components
            builder.Services.AddSingleton<MarketEngine>();

            // Register a default IPriceProvider implementation (RandomWalkProvider)
            builder.Services.AddSingleton<IPriceProvider>(sp => new RandomWalkProvider(seed:12345, drift:0.0, volatility:0.01));

            // Register SimulationService as singleton
            builder.Services.AddSingleton<SimulationService>();

            var host = builder.Build();

            // Initialize default market data so UI shows something immediately
            try
            {
                var engine = host.Services.GetRequiredService<MarketEngine>();
                var provider = host.Services.GetRequiredService<IPriceProvider>();

                // Add a default stock if none present
                if (engine.Stocks.Count ==0)
                {
                    var stock = new Stock { Symbol = "ACME", CurrentPrice =100m };
                    engine.AddStock(stock, provider);
                }

                // Add a default trader if none present
                if (engine.Traders.Count ==0)
                {
                    var trader = new Trader { Name = "Alice", Portfolio = new Portfolio { CashBalance =10000m }, StartingCash =10000m };
                    engine.AddTrader(trader);
                }
            }
            catch
            {
                // swallow any init errors — not critical
            }

            await host.RunAsync();
        }
    }

    /// <summary>
    /// Specifies the type of an order.
    /// </summary>
    public enum OrderType
    {
        Market,
        Limit
    }

    /// <summary>
    /// Specifies whether an order is a buy or sell.
    /// </summary>
    public enum OrderSide
    {
        Buy,
        Sell
    }
}
