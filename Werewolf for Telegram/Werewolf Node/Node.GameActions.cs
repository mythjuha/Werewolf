using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

using Shared.Commands.GameCommands;
using Shared.Enumerations;
using Shared.Interfaces;

using Werewolf_Node.Interfaces;

namespace Werewolf_Node
{
    internal partial class Node : INodeCallbackHandler<StartGameCommandCallback>,
        IGameCallbackHandler<JoinGameCommandCallback>,
        IGameCallbackHandler<JoinButtonRequestCommandCallback>,
        IGameCallbackHandler<ForceStartCommandCallback>,
        IGameCallbackHandler<ExtendCommandCallback>,
        IGameCallbackHandler<FleeCommandCallback>,
        IGameCallbackHandler<PlayerListRequestCommandCallback>
    {
        public async Task ProcessCallback(StartGameCommandCallback callback)
        {
            var channel = this.Platform.ChannelFactory.GetChannel(callback.Channel.PlatformId, callback.Channel.Name);
            var user = this.Platform.UserFactory.GetUser(callback.User.PlatformId, callback.User.Name);
            var source = this.Platform.CallbackSourceFactory.DeserializeSource(callback.Source);

            try
            {
                //double check we don't already have a game...
                var game = Games.FirstOrDefault(x => x.Channel == channel);

                if (game != null)
                {
                    await game.ShowJoinButton(source);
                }
                else
                {
                    game = new Werewolf(this.ServiceProvider, this.Platform, channel, user, callback.GameId, callback.GameMode);

                    await game.Start();

                    Games.Add(game);
                    GamesStarted++;

                    if (source != null)
                    {
                        // Send a reply to show the action has completed
                        await user.Platform.SendMessageToUser(user, new GameMessage("Game was created")
                        {
                            ReplySource = source
                        });
                    }
                }
            }
            catch (Exception e)
            {
                await user.Platform.SendMessageToUser(user, new GameMessage($"An error occured while starting the game: {e.Message}")
                {
                    ReplySource = source
                });

                await this.Platform.SendMessageToChannel(this.Platform.ErrorChannel,
                    new GameMessage($"Error Occured during Node <code>{Program.ClientId}</code> processing <code>GameStartInfo</code>:\n\n{e.ToString()}\n\nData:\n{callback.ToString()}", TextMode.Html));

                //Bot.SendTextMessageAsync(chatId: ErrorGroup, text: $"Error Occured during Node <code>{ClientId}</code> processing <code>GameStartInfo</code>:\n\n{e.ToString()}\n\nData:\n{gsi.ToString()}", parseMode: ParseMode.Html);
            }
        }

        public async Task ProcessCallback(JoinGameCommandCallback callback, Werewolf game)
        {
            var platform = this.ServiceProvider.GetKeyedService<IGamePlatform>(callback.User.PlatformName); // This action could be executed by a bot. Make sure we get the right platform
            var user = platform.UserFactory.GetUser(callback.User.PlatformId, callback.User.Name);
            var source = platform.CallbackSourceFactory.DeserializeSource(callback.Source);

            await game?.AddPlayer(user, source);
        }

        public async Task ProcessCallback(JoinButtonRequestCommandCallback callback, Werewolf game)
        {
            var userPlatform = this.ServiceProvider.GetRequiredKeyedService<IGamePlatform>(callback.User.PlatformName);
            var source = userPlatform.CallbackSourceFactory.DeserializeSource(callback.Source);

            await game.ShowJoinButton(source);
        }

        public async Task ProcessCallback(ForceStartCommandCallback callback, Werewolf game)
        {
            var platform = this.ServiceProvider.GetKeyedService<IGamePlatform>(callback.User.PlatformName); // This action could be executed by a bot. Make sure we get the right platform
            var user = platform.UserFactory.GetUser(callback.User.PlatformId, callback.User.Name);
            var source = platform.CallbackSourceFactory.DeserializeSource(callback.Source);

            await game.ForceStart(user, source);
        }

        public async Task ProcessCallback(ExtendCommandCallback callback, Werewolf game)
        {
            var platform = this.ServiceProvider.GetKeyedService<IGamePlatform>(callback.User.PlatformName); // This action could be executed by a bot. Make sure we get the right platform
            var user = platform.UserFactory.GetUser(callback.User.PlatformId, callback.User.Name);
            var source = platform.CallbackSourceFactory.DeserializeSource(callback.Source);

            await game.ExtendTime(callback);
        }

        public async Task ProcessCallback(FleeCommandCallback callback, Werewolf game)
        {
            var userPlatform = this.ServiceProvider.GetRequiredKeyedService<IGamePlatform>(callback.User.PlatformName);
            var user = userPlatform.UserFactory.GetUser(callback.User.PlatformId, callback.User.Name);
            var source = userPlatform.CallbackSourceFactory.DeserializeSource(callback.Source);

            await game.FleePlayer(user, source);

            //var pfi = JsonSerializer.Deserialize<PlayerFleeInfo>(msg);
            //channel = this.Platform.ChannelFactory.GetChannel(pfi.Channel.Id, pfi.Channel.Name);
            //user = this.Platform.UserFactory.GetUser(pfi.User.PlatformId, pfi.User.Name);
            //game = Games.FirstOrDefault(x => x.Channel == channel);
            //await game?.RemovePlayer(user);
            //break;
        }

        public async Task ProcessCallback(PlayerListRequestCommandCallback callback, Werewolf game)
        {
            await game.OutputPlayers(callback);
        }
    }
}
