using NetCord;
using NetCord.Services.ComponentInteractions;
using Shared.Commands.Actions.GameActions;
using Shared.Commands.GameCommands;
using DiscordPlatform.Factories;

namespace DiscordPlatform.Commands.Actions
{
    public class GameActionsComponent : BaseButtonActionComponent
    {
        public GameActionsComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [ComponentInteraction(JoinGameAction.ActionId)]
        public async Task JoinGame()
        {
            await this.ProccessResponse(new JoinGameCommand());
        }
    }
}
