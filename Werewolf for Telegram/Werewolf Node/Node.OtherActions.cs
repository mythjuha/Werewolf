using System.Threading.Tasks;
using Werewolf.Commands.Actions.GameActions;
using Werewolf.Node.Interfaces;

namespace Werewolf.Node
{
    internal partial class Node : IGameMessageHandler<LynchActionResponseMessage>,
        IGameMessageHandler<CupidFirstPickActionResponseMessage>,
        IGameMessageHandler<CupidSecondPickActionResponseMessage>,
        IGameMessageHandler<DoppelgangerActionResponseMessage>,
        IGameMessageHandler<MayorRevealActionResponseMessage>,
        IGameMessageHandler<PacifistPeaceActionResponseMessage>,
        IGameMessageHandler<WildChildRoleModelActionResponseMessage>
    {
        public Task ProcessMessage(LynchActionResponseMessage callback, Game game)
        {
            return game.Lynch(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(CupidFirstPickActionResponseMessage callback, Game game)
        {
            return game.CupidFirstPick(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(CupidSecondPickActionResponseMessage callback, Game game)
        {
            return game.CupidSecondPick(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(DoppelgangerActionResponseMessage callback, Game game)
        {
            return game.DoppelGangerRoleModel(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(MayorRevealActionResponseMessage callback, Game game)
        {
            return game.MayorReveal(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(PacifistPeaceActionResponseMessage callback, Game game)
        {
            return game.PacifistPeace(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(WildChildRoleModelActionResponseMessage callback, Game game)
        {
            return game.WildChildRoleModel(game.RehydrateActionResponse(callback));
        }
    }
}
