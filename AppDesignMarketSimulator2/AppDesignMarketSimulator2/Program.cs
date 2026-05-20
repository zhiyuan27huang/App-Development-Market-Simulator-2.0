using AppDesignMarketSimulator2.Client.Pages;
using AppDesignMarketSimulator2.Client.Models;
using AppDesignMarketSimulator2.Client;
using ServerApp = AppDesignMarketSimulator2.Components.App;
using AppDesignMarketSimulator2.Client.Services;

namespace AppDesignMarketSimulator2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents()
                .AddInteractiveWebAssemblyComponents();

            // Register shared services used by interactive components when prerendering on server
            builder.Services.AddSingleton<MarketEngine>();
            builder.Services.AddSingleton<IPriceProvider>(sp => new RandomWalkProvider(seed:12345, drift:0.0, volatility:0.01));
            builder.Services.AddSingleton<SimulationService>();

            // Add antiforgery services so interactive components that require antiforgery are supported
            builder.Services.AddAntiforgery();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseWebAssemblyDebugging();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // Serve Blazor WebAssembly framework files from the client app
            app.UseBlazorFrameworkFiles();
            app.UseStaticFiles();

            // Enable routing so endpoints (including the Blazor WASM client) are executed
            app.UseRouting();

            // If you add authentication/authorization, call them here before antiforgery
            // app.UseAuthentication();
            // app.UseAuthorization();

            // Enable antiforgery middleware between UseRouting and endpoint mapping as required
            app.UseAntiforgery();

            // IMPORTANT: Do not map server-side interactive components in this host when serving
            // a Blazor WebAssembly client. Mapping server interactive components injects SignalR
            // and related scripts into the browser which will attempt to connect and can cause
            // heavy CPU/network usage and UI lag. Keep this host focused on serving static
            // WebAssembly assets and use a separate server project for interactive server components.

            // app.MapRazorComponents<ServerApp>()
            // .AddInteractiveServerRenderMode()
            // .AddInteractiveWebAssemblyRenderMode()
            // .AddAdditionalAssemblies(typeof(Client._Imports).Assembly);

            // Fallback to the client app's index.html so the WASM app can bootstrap
            app.MapFallbackToFile("index.html");

            app.Run();
        }
    }
}
