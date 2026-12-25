using System.Threading.Tasks;
using Shared.Commands.Actions.GameActions;
using Werewolf_Node.Interfaces;

namespace Werewolf_Node
{
    internal partial class Node : IGameMessageHandler<LynchActionResponseMessage>,
        IGameMessageHandler<CupidFirstPickActionResponseMessage>,
        IGameMessageHandler<CupidSecondPickActionResponseMessage>,
        IGameMessageHandler<DoppelgangerActionResponseMessage>,
        IGameMessageHandler<MayorRevealActionResponseMessage>,
        IGameMessageHandler<PacifistPeaceActionResponseMessage>,
        IGameMessageHandler<WildChildRoleModelActionResponseMessage>
    {
        public Task ProcessMessage(LynchActionResponseMessage callback, Werewolf game)
        {
            return game.Lynch(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(CupidFirstPickActionResponseMessage callback, Werewolf game)
        {
            return game.CupidFirstPick(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(CupidSecondPickActionResponseMessage callback, Werewolf game)
        {
            return game.CupidSecondPick(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(DoppelgangerActionResponseMessage callback, Werewolf game)
        {
            return game.DoppelGangerRoleModel(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(MayorRevealActionResponseMessage callback, Werewolf game)
        {
            return game.MayorReveal(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(PacifistPeaceActionResponseMessage callback, Werewolf game)
        {
            return game.PacifistPeace(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(WildChildRoleModelActionResponseMessage callback, Werewolf game)
        {
            return game.WildChildRoleModel(game.RehydrateActionResponse(callback));
        }
    }
}
