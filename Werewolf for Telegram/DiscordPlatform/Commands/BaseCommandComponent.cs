using Werewolf.Discord.Factories;
using Werewolf.Discord.Model;
using Microsoft.Extensions.DependencyInjection;
using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using Werewolf.Commands;
using Werewolf.Interfaces;

namespace Werewolf.Discord.Commands
{
    public class BaseCommandComponent : ApplicationCommandModule<ApplicationCommandContext>
    {
        protected IServiceProvider ServiceProvider { get; }
        protected Platform Platform { get; }
        protected DiscordUserFactory UserFactory { get; }
        protected DiscordChannelFactory ChannelFactory { get; }

        public BaseCommandComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory)
        {
            this.ServiceProvider = serviceProvider;
            this.Platform = platform;
            this.ChannelFactory = channelFactory;
            this.UserFactory = userFactory;
        }

        public async Task ProccessResponse<T>(T response) where T: GameCommand
        {
            InteractionCallbackResponse? interactionResponse = null;

            try
            {
                interactionResponse = await this.Context.Interaction.SendResponseAsync(InteractionCallback.DeferredMessage(MessageFlags.Ephemeral));
            }
            catch
            {
                // Response could throw an error mainly when the program is halted because of a breakpoint during debugging
            }

            response.User = this.UserFactory.GetUser(this.Context.User);
            response.Channel = this.ChannelFactory.GetChannel(this.Context.Channel);
            //response.Source = interactionResponse == null ? null : new InteractionCallbackSource(this.Context.Interaction.ApplicationId, this.Context.Interaction.Token);
            response.Source = new InteractionSource(this.Context.Interaction);

            var commandListener = this.ServiceProvider.GetRequiredService<IGameCommandListener<T>>();
            await commandListener.ProcessCommand(response, this.Platform);
        }
    }
}
