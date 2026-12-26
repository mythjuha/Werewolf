using Werewolf.Discord.Factories;
using Werewolf.Discord.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NetCord.Rest;
using NetCord.Services.ComponentInteractions;
using Werewolf.Commands;
using Werewolf.Interfaces;

namespace Werewolf.Discord.Commands
{
    public class BaseButtonActionComponent : ComponentInteractionModule<ButtonInteractionContext>
    {
        private IServiceProvider ServiceProvider { get; }
        private ILogger Log { get; }

        private Platform Platform { get; }
        private DiscordUserFactory UserFactory { get; }
        protected DiscordChannelFactory ChannelFactory { get; }

        public BaseButtonActionComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory)
        {
            this.ServiceProvider = serviceProvider;
            this.Log = serviceProvider.GetRequiredService<ILogger<BaseButtonActionComponent>>();

            this.Platform = platform;
            this.ChannelFactory = channelFactory;
            this.UserFactory = userFactory;
        }

        public async Task ProccessResponse<T>(T response) where T: GameCommand
        {
            InteractionCallbackResponse? interactionResponse = null;

            try
            {
                interactionResponse = await this.Context.Interaction.SendResponseAsync(InteractionCallback.DeferredModifyMessage);
            }
            catch (Exception ex)
            {
                this.Log.LogError(ex, "Error occurred while sending interaction response.");
                // Response could throw an error mainly when the program is halted because of a breakpoint during debugging
            }

            if (response.User == null)
                response.User = this.UserFactory.GetUser(this.Context.User);

            if (response.Channel == null)
                response.Channel = this.ChannelFactory.GetChannel(this.Context.Channel);

            if (interactionResponse != null)
                response.Source = new InteractionCallbackSource(this.Context.Interaction.ApplicationId, this.Context.Interaction.Token);
            else if (this.Context.Interaction.Message.Flags.HasFlag(NetCord.MessageFlags.Ephemeral))
                response.Source = new InteractionModifyMessageSource(this.Context.Interaction.ApplicationId, this.Context.Interaction.Token, this.Context.Interaction.Message.ChannelId, this.Context.Interaction.Message.Id); // Only modify Ephemeral (user-only) messages, not channel messages

            var commandListener = this.ServiceProvider.GetRequiredService<IGameCommandListener<T>>();
            await commandListener.ProcessCommand(response, this.Platform);
        }
    }
}
