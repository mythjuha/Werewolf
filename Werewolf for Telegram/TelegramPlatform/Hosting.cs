using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Shared.Interfaces;
using TelegramPlatform.Factories;

namespace TelegramPlatform
{
    public static class Hosting
    {
        public static IHostBuilder UseTelegram(this IHostBuilder host)
        {
            host.ConfigureServices((hostContext, services) =>
            {
                services.AddSingleton<IGamePlatform>(sp =>
                {
                    var telegramSettings = sp.GetRequiredService<TelegramSettings>();
                    return new Platform(telegramSettings.ApiToken);
                });

                services.AddSingleton<IChannelFactory, TelegramChannelFactory>();
            });

            return host;
        }
    }
}
