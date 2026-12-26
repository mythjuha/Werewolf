using Werewolf.Discord.Factories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetCord;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Hosting.Services.ComponentInteractions;
using NetCord.Services.ComponentInteractions;
using Werewolf.Interfaces;

namespace Werewolf.Discord
{
    public static class Hosting
    {
        public static void Initialize(IHost host)
        {
            host.AddModules(typeof(Hosting).Assembly);
        }

        public static IServiceCollection UseDiscord(this IServiceCollection services, String botToken, Boolean handleCommands = false)
        {
            services.AddDiscordGateway(options =>
            {
                options.Token = botToken;
                //options.Intents =
                //  GatewayIntents.GuildMessages
                //| GatewayIntents.DirectMessages
                //| GatewayIntents.MessageContent
                //| GatewayIntents.DirectMessageReactions
                //| GatewayIntents.GuildMessageReactions
                ;
            })
                .AddGatewayHandlers(typeof(Hosting).Assembly)
                //.AddComponentInteractions<ModalInteraction, ModalInteractionContext>()
                ;

            if (handleCommands)
            {
                services.AddApplicationCommands()
                        .AddComponentInteractions<ButtonInteraction, ButtonInteractionContext>()
                        .AddComponentInteractions<StringMenuInteraction, StringMenuInteractionContext>();
            }

            services.AddSingleton<Platform>();
            services.AddSingleton<DiscordChannelFactory>();
            services.AddSingleton<DiscordMessageFactory>();
            services.AddSingleton<DiscordUserFactory>();
            services.AddSingleton<InteractionCallbackSourceFactory>();
            services.AddSingleton<IChannelFactory, DiscordChannelFactory>(sp => sp.GetRequiredService<DiscordChannelFactory>());
            services.AddSingleton<IMessageFactory, DiscordMessageFactory>(sp => sp.GetRequiredService<DiscordMessageFactory>());
            services.AddSingleton<IUserFactory, DiscordUserFactory>(sp => sp.GetRequiredService<DiscordUserFactory>());
            services.AddSingleton<ICallbackSourceFactory, InteractionCallbackSourceFactory>(sp => sp.GetRequiredService<InteractionCallbackSourceFactory>());

            //services.AddSingleton<IGamePlatform, Platform>(sp => sp.GetRequiredService<Platform>());
            services.AddKeyedSingleton<IGamePlatform, Platform>(Platform.Name, (sp, key) => sp.GetRequiredService<Platform>());

            return services;
        }
    }
}
