using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Werewolf.Commands.AdminCommands;
using Werewolf.Interfaces;

using Werewolf.Node.Interfaces;

namespace Werewolf.Node
{
    internal partial class Node : IGameMessageHandler<SmiteCommandMessage>
    {
        public async Task ProcessMessage(SmiteCommandMessage callback, Game game)
        {
            var userPlatform = this.ServiceProvider.GetRequiredKeyedService<IGamePlatform>(callback.User.PlatformName);
            var source = userPlatform.CallbackSourceFactory.DeserializeSource(callback.Source);

            var targetPlatform = this.ServiceProvider.GetRequiredKeyedService<IGamePlatform>(callback.Target.PlatformName);
            var target = targetPlatform.UserFactory.GetUser(callback.Target.PlatformId, callback.Target.Name);

            await game.FleePlayer(target, source);

            //var psi = JsonSerializer.Deserialize<PlayerSmiteInfo>(msg);
            //channel = this.Platform.ChannelFactory.GetChannel(psi.Channel.Id, psi.Channel.Name);
            //user = this.Platform.UserFactory.GetUser(psi.User.PlatformId, psi.User.Name);
            //game = Games.FirstOrDefault(x => x.Channel == channel);
            //await game?.FleePlayer(user);
            //break;
        }
    }
}
