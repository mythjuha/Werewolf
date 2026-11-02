using DevPlayerPlatform;
using Microsoft.Extensions.Hosting;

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
                .ConfigureServices((hostContext, services) =>
                {
                    services.UseDevPlayerPlatform(Hosting.DevPlatformSource.Bot);
                });

            await builder.Build().RunAsync();
        }
    }
}