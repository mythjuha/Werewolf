using System.Threading.Tasks;
using Shared.Commands.Actions.GameActions;
using Werewolf_Node.Interfaces;

namespace Werewolf_Node
{
    internal partial class Node : IGameCallbackHandler<LynchActionResponseCallback>,
        IGameCallbackHandler<CupidFirstPickActionResponseCallback>,
        IGameCallbackHandler<CupidSecondPickActionResponseCallback>,
        IGameCallbackHandler<DoppelgangerActionResponseCallback>,
        IGameCallbackHandler<MayorRevealActionResponseCallback>,
        IGameCallbackHandler<PacifistPeaceActionResponseCallback>,
        IGameCallbackHandler<WildChildRoleModelActionResponseCallback>
    {
        public Task ProcessCallback(LynchActionResponseCallback callback, Werewolf game)
        {
            return game.Lynch(callback);
        }

        public Task ProcessCallback(CupidFirstPickActionResponseCallback callback, Werewolf game)
        {
            return game.CupidFirstPick(callback);
        }

        public Task ProcessCallback(CupidSecondPickActionResponseCallback callback, Werewolf game)
        {
            return game.CupidSecondPick(callback);
        }

        public Task ProcessCallback(DoppelgangerActionResponseCallback callback, Werewolf game)
        {
            return game.DoppelGangerRoleModel(callback);
        }

        public Task ProcessCallback(MayorRevealActionResponseCallback callback, Werewolf game)
        {
            return game.MayorReveal(callback);
        }

        public Task ProcessCallback(PacifistPeaceActionResponseCallback callback, Werewolf game)
        {
            return game.PacifistPeace(callback);
        }

        public Task ProcessCallback(WildChildRoleModelActionResponseCallback callback, Werewolf game)
        {
            return game.WildChildRoleModel(callback);
        }
    }
}
