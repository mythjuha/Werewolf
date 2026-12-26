using Microsoft.Extensions.DependencyInjection;

using NetCord.Rest;
using NetCord.Services.ComponentInteractions;
using Werewolf.Interfaces;

using Werewolf.Discord.Factories;
using Werewolf.Discord.Model;
using Werewolf.Commands;

namespace Werewolf.Discord.Commands
{
    public class BaseOptionsComponent : ComponentInteractionModule<StringMenuInteractionContext>
    {
        private IServiceProvider ServiceProvider { get; }
        private Platform Platform { get; }
        private DiscordChannelFactory ChannelFactory { get; }
        private DiscordUserFactory UserFactory { get; }

        public BaseOptionsComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory)
        {
            this.ServiceProvider = serviceProvider;
            this.Platform = platform;
            this.ChannelFactory = channelFactory;
            this.UserFactory = userFactory;
        }

        public async Task ProccessResponse<T>() where T: GameCommand
        {
            InteractionCallbackResponse? interactionResponse = null;

            try
            {
                interactionResponse = await this.Context.Interaction.SendResponseAsync(InteractionCallback.DeferredModifyMessage);
            }
            catch
            {
                // Response could throw an error mainly when the program is halted because of a breakpoint during debugging
            }            

            var commandListener = this.ServiceProvider.GetRequiredService<IGameCommandListener<T>>();

            var channel = this.ChannelFactory.GetChannel(this.Context.Channel);
            var user = this.UserFactory.GetUser(this.Context.User);

            var gameCommand = Activator.CreateInstance<T>();
            gameCommand.Platform = this.Platform;
            gameCommand.User = user;
            gameCommand.Channel = channel;
            gameCommand.Source = interactionResponse == null ? null : new InteractionCallbackSource(this.Context.Interaction.ApplicationId, this.Context.Interaction.Token);

            if (gameCommand is IActionResponse actionResponse)
            {
                var selectedValue = this.Context.SelectedValues.Single();
                actionResponse.Value = selectedValue == "NULL" ? null : selectedValue;
            }

            await commandListener.ProcessCommand(gameCommand, this.Platform);
        }
    }
}
