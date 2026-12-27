using NetCord;
using NetCord.Services.ApplicationCommands;
using NetCord.Services.ComponentInteractions;

using Werewolf.Commands.AdminCommands;
using Werewolf.Commands.HelpCommands;
using Werewolf.Discord.Factories;

namespace Werewolf.Discord.Commands
{
    [SlashCommand("help", "Get game and role information")]
    public class HelpCommands : BaseCommandComponent
    {
        public HelpCommands(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [SubSlashCommand("rolelist", "Shows information about the available roles")]
        public async Task RoleList()
        {
            await this.ProccessResponse(new RoleListCommand());
        }
    }

    public class HelpActionsComponent : BaseButtonActionComponent
    {
        public HelpActionsComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [ComponentInteraction(AboutCommandAction.ActionId)]
        public async Task AboutRole(String role)
        {
            await this.ProccessResponse(new AboutCommand(role));
        }
    }
}
