using NetCord;
using NetCord.Services.ComponentInteractions;

using Werewolf.Discord.Factories;
using Werewolf.Commands.GameCommands;

namespace Werewolf.Discord.Commands.Actions
{
    public class OtherCommandActionsComponent : BaseButtonActionComponent
    {
        public OtherCommandActionsComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [ComponentInteraction(NotifyNextGameAction.ActionId)]
        public async Task NotifyNextGame(Int64 channelId, String result)
        {
            await this.ProccessResponse(new NotifyNextGameCommand() 
            { 
                Channel = this.ChannelFactory.GetChannel(channelId, null),
                Cancel = result == "cancel"
            });
        }
    }
}
