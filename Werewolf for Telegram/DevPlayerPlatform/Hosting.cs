using Werewolf.Bot.Platform.Extensions;
using Werewolf.Bot.Platform.Factories;
using Microsoft.Extensions.DependencyInjection;
using Werewolf.Interfaces;

namespace Werewolf.Bot.Platform
{
    public static class Hosting
    {
        public enum DevPlatformSource
        {
            Control,
            Node,
            Bot
        }

        public static IServiceCollection UseDevPlayerPlatform(this IServiceCollection services, DevPlatformSource platformSource)
        {
            services.AddSingleton<BotUserFactory>();
            services.AddSingleton<InteractionCallbackSourceFactory>();
            services.AddSingleton<Platform>(sp => new(sp, platformSource.GetReceivePort(), platformSource.GetDestinationPort(), sp.GetRequiredService<BotUserFactory>(), sp.GetRequiredService<InteractionCallbackSourceFactory>()));
            services.AddKeyedSingleton<IGamePlatform, Platform>(Platform.Name, (sp, key) => sp.GetRequiredService<Platform>());
            services.AddHostedService(sp => sp.GetRequiredService<Platform>());
            return services;
        }
    }
}
