using NetCord;
using NetCord.Services.ComponentInteractions;
using Werewolf.Commands.Actions.GameActions;
using Werewolf.Commands.GameCommands;
using Werewolf.Discord.Factories;

namespace Werewolf.Discord.Commands.Actions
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
