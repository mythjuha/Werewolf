using NetCord;
using NetCord.Services.ComponentInteractions;
using Werewolf.Commands.Actions.AdminActions;
using Werewolf.Commands.AdminCommands;
using Werewolf.Discord.Factories;

namespace Werewolf.Discord.Commands.Actions
{
    public class AdminActionsComponent : BaseButtonActionComponent
    {
        public AdminActionsComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [ComponentInteraction(ToggleRoleAction.ActionId)]
        public async Task ToggleRole(Int64 channelId, String role)
        {
            await this.ProccessResponse(new ToggleRoleCommand(role)
            {
                Channel = this.ChannelFactory.GetChannel(channelId, null) // Set the channel based on the parameter. Do not get it from the context as it could be from a DM
            });
        }
    }
}
