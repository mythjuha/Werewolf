using DevPlayerPlatform;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;

namespace DevPlayer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Title = $"BOT PLAYERS";

            var builder = Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                })
              .ConfigureLogging((context, logging) =>
              {
                  // Remove the default logging providers
                  logging.ClearProviders();

                  // Allow NLog to handle filtering
                  logging.SetMinimumLevel(LogLevel.Trace);

                  // Register NLog using appsettings.json
                  logging.AddNLog(context.Configuration);
              })
                .ConfigureServices((hostContext, services) =>
                {
                    services.UseDevPlayerPlatform(Hosting.DevPlatformSource.Bot);
                });

            await builder.Build().RunAsync();
        }
    }
}