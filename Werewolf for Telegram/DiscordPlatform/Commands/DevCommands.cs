using NetCord.Services.ApplicationCommands;
using Werewolf.Commands.DevCommands;
using Werewolf.Discord.Factories;

namespace Werewolf.Discord.Commands
{
    [SlashCommand("developer", "Developer only commands")]
    public class DevCommands : BaseCommandComponent
    {
        public DevCommands(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [SubSlashCommand("addnodes", "Adds new nodes")]
        public async Task AddNodes([SlashCommandParameter(Name = "count", Description = "The number of nodes to be added")] Int32? nodeCount = null)
        {
            await this.ProccessResponse(new StartNodesCommand(nodeCount ?? 1));
        }


        [SubSlashCommand("skipvote", "Skips voting")]
        public async Task SkipVote()
        {
            await this.ProccessResponse(new SkipVoteCommand());
        }


        [SubSlashCommand("test", "Tests something")]
        public async Task Test()
        {
            await this.ProccessResponse(new TestCommand());
        }


        [SubSlashCommand("addbots", "Adds bots to the game for testing purposes")]
        public async Task AddBots([SlashCommandParameter(Name = "count", Description = "The number of bots to be added")] Int32? botCount = null)
        {
            await this.ProccessResponse(new AddBotsCommand(botCount));
        }

        [SubSlashCommand("stopnode", "Signals a node to shutdown itself")]
        public async Task StopNode([SlashCommandParameter(Name = "nodeid", Description = "The ID of the node to shutdown")] String nodeId)
        {
            await this.ProccessResponse(new StopNodeCommand()
            {
                NodeId = nodeId
            });
        }

        [SubSlashCommand("killnode", "Forcefully terminates a node")]
        public async Task KillNode([SlashCommandParameter(Name = "nodeid", Description = "The ID of the node to terminate")] String nodeId)
        {
            await this.ProccessResponse(new StopNodeCommand()
            {
                NodeId = nodeId,
                Kill = true
            });
        }
    }
}
