using System.Threading.Tasks;
using Werewolf.Commands.Actions.GameActions.DayActions;
using Werewolf.Node.Interfaces;

namespace Werewolf.Node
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
        public Task ProcessMessage(BlackSmithActionResponseMessage callback, Game game)
        {
            return game.BlacksmithSpreadSilver(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(ChefActionResponseMessage callback, Game game)
        {
            return game.Chef(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(DetectiveActionResponseMessage callback, Game game)
        {
            return game.Detective(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(GunnerActionResponseMessage callback, Game game)
        {
            return game.Gunner(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(PumpkinActionResponseMessage callback, Game game)
        {
            return game.Pumpkin(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(SandmanActionResponseMessage callback, Game game)
        {
            return game.Sandman(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(TroubleMakerActionResponseMessage callback, Game game)
        {
            return game.TroubleMaker(game.RehydrateActionResponse(callback));
        }
    }
}
