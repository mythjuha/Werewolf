using System.Threading.Tasks;
using Shared.Commands.Actions.GameActions.DayActions;
using Werewolf_Node.Interfaces;

namespace Werewolf_Node
{
    internal partial class Node : 
         IGameMessageHandler<BlackSmithActionResponseMessage>,
         IGameMessageHandler<ChefActionResponseMessage>,
         IGameMessageHandler<DetectiveActionResponseMessage>,
         IGameMessageHandler<GunnerActionResponseMessage>,
         IGameMessageHandler<PumpkinActionResponseMessage>,
         IGameMessageHandler<SandmanActionResponseMessage>,
         IGameMessageHandler<TroubleMakerActionResponseMessage>
    {
        public Task ProcessMessage(BlackSmithActionResponseMessage callback, Werewolf game)
        {
            return game.BlacksmithSpreadSilver(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(ChefActionResponseMessage callback, Werewolf game)
        {
            return game.Chef(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(DetectiveActionResponseMessage callback, Werewolf game)
        {
            return game.Detective(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(GunnerActionResponseMessage callback, Werewolf game)
        {
            return game.Gunner(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(PumpkinActionResponseMessage callback, Werewolf game)
        {
            return game.Pumpkin(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(SandmanActionResponseMessage callback, Werewolf game)
        {
            return game.Sandman(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(TroubleMakerActionResponseMessage callback, Werewolf game)
        {
            return game.TroubleMaker(game.RehydrateActionResponse(callback));
        }
    }
}
