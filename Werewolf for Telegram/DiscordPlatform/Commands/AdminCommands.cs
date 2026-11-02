using NetCord.Services.ApplicationCommands;
using Shared.Commands.AdminCommands;
using DiscordPlatform.Factories;
using DiscordPlatform.Providers;
using NetCord;
using Shared.Commands.GameCommands;

namespace DiscordPlatform.Commands
{
    [SlashCommand("admin", "Developer only commands")]
    public class AdminCommand : BaseCommandComponent
    {
        public AdminCommand(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [SubSlashCommand("togglerole", "Enables or disables a role")]
        public async Task ToggleRole(
            [SlashCommandParameter(Name = "role", Description = "The name of the role to be toggled on/off, or 'enableall' or 'disableall'", AutocompleteProviderType = typeof(ToggleRoleProvider))] String roleName)
        {
            await this.ProccessResponse(new ToggleRoleCommand(roleName));
        }

        [SubSlashCommand("validateroles", "Validates the role selection")]
        public async Task ValidateRoles()
        {
            await this.ProccessResponse(new ValidateRolesCommand());
        }

        [SubSlashCommand("smite", "Removes a player from the game")]
        public async Task Smite(
            [SlashCommandParameter(Description = "The player to remove")] User user
            )
        {
            await this.ProccessResponse(new SmiteCommand()
            {
                Target = this.UserFactory.GetUser(user)
            });
        }

    }
}
