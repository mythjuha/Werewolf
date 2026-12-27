using Werewolf.Discord.Factories;
using NetCord.Services.ApplicationCommands;
using Werewolf.Commands.GameCommands;

namespace Werewolf.Discord.Commands
{
    public class GameCommands : BaseCommandComponent
    {
        public GameCommands(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [SlashCommand("start", "Creates a new game")]
        public async Task Create()
        {
            await this.ProccessResponse(new StartGameCommand());
        }

        [SlashCommand("startchaos", "Creates a new chaos game")]
        public async Task CreateChaos()
        {
            await this.ProccessResponse(new StartGameCommand() { GameMode = GameMode.Chaos });
        }

        [SlashCommand("extend", "Extends the period before the game starts")]
        public async Task Extend(
            [SlashCommandParameter(Name = "seconds", Description = "The number of seconds you wish to extend the countdown timer'")] Int32? seconds = null)
        {
            await this.ProccessResponse(new ExtendCommand()
            {
                Seconds = seconds
            });
        }

        [SlashCommand("flee", "Leave the game")]
        public async Task Flee()
        {
            await this.ProccessResponse(new FleeCommand());
        }

        [SlashCommand("forcestart", "Starts the game immediatly without waiting for the countdown")]
        public async Task ForceStart()
        {
            await this.ProccessResponse(new ForceStartCommand());
        }

        [SlashCommand("join", "Joins the current game")]
        public async Task Join()
        {
            await this.ProccessResponse(new JoinGameCommand());
        }

        [SlashCommand("joinbutton", "Show a join button to the user")]
        public async Task JoinButtonRequest()
        {
            // Why do we have this command?
            await this.ProccessResponse(new JoinButtonRequestCommand());
        }

        [SlashCommand("players", "Show a list of the players in the current game")]
        public async Task PlayerListRequest()
        {
            // Why do we have this command?
            await this.ProccessResponse(new PlayerListRequestCommand());
        }

        [SlashCommand("notify", "Notifies you when the next game starts")]
        public async Task NotifyNextGames()
        {
            await this.ProccessResponse(new NotifyNextGameCommand());
        }

        [SlashCommand("cancelnotify", "Cancels your notification for the next game")]
        public async Task CancelNotifyNextGames()
        {
            await this.ProccessResponse(new NotifyNextGameCommand()
            {
                Cancel = true
            });
        }
    }
}
