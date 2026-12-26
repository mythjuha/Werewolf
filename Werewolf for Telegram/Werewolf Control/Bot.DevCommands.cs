using Werewolf.Database;
using Microsoft.Extensions.DependencyInjection;
using Werewolf;
using Werewolf.Commands.Actions.GameActions.NightActions;
using Werewolf.Commands.DevCommands;
using Werewolf.Commands.GameCommands;
using Werewolf.Interfaces;
using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Werewolf.Control.Helpers;
using Werewolf.Control.Models;

namespace Werewolf.Control
{
    internal partial class Bot :
        IGameCommandListener<SkipVoteCommand>,
        IGameCommandListener<TestCommand>, 
        IGameCommandListener<AddBotsCommand>,
        IGameCommandListener<StopNodeCommand>,
        IGameCommandListener<LoadLanguageCommand>
    {
        public Task ProcessCommand(SkipVoteCommand command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(TestCommand command, IGamePlatform platform)
        {
            Node node;
            GameInfo game;

            lock (this.Nodes)
            {
                node = this.Nodes.FirstOrDefault();
                game = node?.Games.FirstOrDefault();
            }

            if (node == null || game == null)
                return Task.CompletedTask;

            var testCommand = new EatActionResponse()
            {
                Channel = command.Channel,
                User = command.User,
                Source = command.Source
            };

            var info = JsonSerializer.Serialize(testCommand.GetMessage());
            node.Broadcast(info);

            return Task.CompletedTask;
        }

        public async Task ProcessCommand(AddBotsCommand command, IGamePlatform platform)
        {
            GameInfo game;
            Node node;

            lock (this.Nodes)
            {
                this.GetChannelGameAndNode(command.Channel, out game, out node);
            }

            if (game == null || node == null)
                return;

            var botPlatform = this.ServiceProvider.GetRequiredService<Werewolf.Bot.Platform.Platform>();

            using (var db = new WWCoreContext())
            {
                var players = db.Players.Where(o => o.PlatformName == botPlatform.PlatformName).ToList();

                if (command.BotCount != null)
                    players = players.Take(Math.Min(command.BotCount.Value, players.Count)).ToList();

                var message = await platform.SendMessageToChannel(command.Channel, new GameMessage($"Starting {players.Count} bots ...")
                {
                    ReplySource = command.Source
                });

                foreach (var p in players)
                {
                    var joinMessage = new JoinGameCommandMessage()
                    {
                        User = new() { PlatformName = p.PlatformName, PlatformId = p.PlatformId, Name = p.Name},
                        Channel = new() { PlatformName = game.PlatformName, PlatformId = game.ChannelId, Name = game.ChannelName }
                    };

                    var json = JsonSerializer.Serialize(joinMessage);
                    node.Broadcast(json);
                }
            }
        }

        public async Task ProcessCommand(StopNodeCommand command, IGamePlatform platform)
        {
            var node = StaticBot.Nodes.FirstOrDefault(x => x.ClientId == command.NodeId);

            if (node == null)
            {
                await command.Platform.SendMessageToUser(command.User, new GameMessage($"No node with that ID found.")
                {
                    ReplySource = command.Source
                });

                return;
            }

            node.ShuttingDown = true;
            await this.ProcessActionResponse(command, command.GetMessage());

            node?.ShutDown(command.Kill);

            await command.Platform.SendMessageToUser(command.User, new GameMessage(command.Kill ?
                $"Node {node.ClientId} will shut down" :
                $"Node {node.ClientId} will stop accepting games")
            {
                ReplySource = command.Source
            });
        }

        public Task ProcessCommand(LoadLanguageCommand command, IGamePlatform platform)
        {
            throw new NotImplementedException();
        }
    }
}
