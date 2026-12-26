using Microsoft.Extensions.DependencyInjection;

using Werewolf.Interfaces;
using Werewolf.Telegram.Factories;

namespace Werewolf.Telegram
{
    public static class Hosting
    {
        public static IServiceCollection UseTelegram(this IServiceCollection services, String botToken)
        {
            services.AddTransient(o => new TelegramSettings(botToken));

            services.AddSingleton<IChannelFactory, TelegramChannelFactory>();
            services.AddSingleton<IMessageFactory, TelegramMessageFactory>();
            services.AddSingleton<IUserFactory, TelegramUserFactory>();
            services.AddKeyedSingleton<IGamePlatform, Platform>(Platform.Name, (sp, key) => sp.GetRequiredService<Platform>());

            return services;
        }
    }
}
