using DiscordPlatform.Factories;
using DiscordPlatform.Model;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Rest;
using NetCord.Services.ComponentInteractions;
using Shared.Commands;
using Shared.Interfaces;

namespace DiscordPlatform.Commands
{
    public class BaseButtonActionComponent : ComponentInteractionModule<ButtonInteractionContext>
    {
        private IServiceProvider ServiceProvider { get; }
        private Platform Platform { get; }
        private DiscordUserFactory UserFactory { get; }
        protected DiscordChannelFactory ChannelFactory { get; }

        public BaseButtonActionComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory)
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
                interactionResponse = await this.Context.Interaction.SendResponseAsync(InteractionCallback.DeferredModifyMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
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
