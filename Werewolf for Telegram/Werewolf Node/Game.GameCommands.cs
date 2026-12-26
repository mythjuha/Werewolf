using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.Extensions.DependencyInjection;

using Werewolf;
using Werewolf.Commands.GameCommands;
using Werewolf.Enumerations;
using Werewolf.Interfaces;

using Werewolf.Node.Extensions;


namespace Werewolf.Node
{
    internal partial class Game
    {
        public async Task ExtendTime(ExtendCommandMessage callback) // IUser user, bool admin, int seconds)
        {
            if (this.State != GameState.Joining)
                return;

            var p = this.Players.FirstOrDefault(x => x.User.Equals(callback.User));

            if (p != null)
            {
                if (this.HaveExtended.Contains(p.User.PlatformId) && !callback.IsAdmin)
                {
                    await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("CantExtend"))
                    {
                        ReplySource = p.Platform.CallbackSourceFactory.DeserializeSource(callback.Source)
                    });

                    return;
                }

                _secondsToAdd = callback.Seconds;
                this.HaveExtended.Add(p.User.PlatformId);

                await p.Platform.SendMessageToUser(p.User, new GameMessage("Command accepted")
                {
                    ReplySource = p.Platform.CallbackSourceFactory.DeserializeSource(callback.Source)
                });
            }
        }

        public async Task OutputPlayers(PlayerListRequestCommandMessage callback)
        {
            var userPlatform = this.ServiceProvider.GetRequiredKeyedService<IGamePlatform>(callback.User.PlatformName);
            var source = userPlatform.CallbackSourceFactory.DeserializeSource(callback.Source);

            if (source != null)
            {
                // Only prevent spam for general messages, not DM's

                if (!((DateTime.Now - this.LastPlayersOutput).TotalSeconds > (10)))
                    return;

                this.LastPlayersOutput = DateTime.Now;
            }

            try
            {
                await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(this.GetLocaleString(PlayerListMessage != null ? "LatestList" : "UnableToGetList"), TextMode.Html)
                {
                    ReplySource = source
                });
            }
            catch { }
        }
    }
}
