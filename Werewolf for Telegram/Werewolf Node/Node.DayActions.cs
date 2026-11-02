using System.Threading.Tasks;
using Shared.Commands.Actions.GameActions.DayActions;
using Werewolf_Node.Interfaces;

namespace Werewolf_Node
{
    internal partial class Node : 
         IGameCallbackHandler<BlackSmithActionResponseCallback>,
         IGameCallbackHandler<ChefActionResponseCallback>,
         IGameCallbackHandler<DetectiveActionResponseCallback>,
         IGameCallbackHandler<GunnerActionResponseCallback>,
         IGameCallbackHandler<PumpkinActionResponseCallback>,
         IGameCallbackHandler<SandmanActionResponseCallback>,
         IGameCallbackHandler<TroubleMakerActionResponseCallback>
    {
        public Task ProcessCallback(BlackSmithActionResponseCallback callback, Werewolf game)
        {
            return game.BlacksmithSpreadSilver(callback);
        }

        public Task ProcessCallback(ChefActionResponseCallback callback, Werewolf game)
        {
            return game.Chef(callback);
        }

        public Task ProcessCallback(DetectiveActionResponseCallback callback, Werewolf game)
        {
            return game.Detective(callback);
        }

        public Task ProcessCallback(GunnerActionResponseCallback callback, Werewolf game)
        {
            return game.Gunner(callback);
        }

        public Task ProcessCallback(PumpkinActionResponseCallback callback, Werewolf game)
        {
            return game.Pumpkin(callback);
        }

        public Task ProcessCallback(SandmanActionResponseCallback callback, Werewolf game)
        {
            return game.Sandman(callback);
        }

        public Task ProcessCallback(TroubleMakerActionResponseCallback callback, Werewolf game)
        {
            return game.TroubleMaker(callback);
        }
    }
}
