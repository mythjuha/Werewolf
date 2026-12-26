using System.Threading.Tasks;
using Werewolf.Commands.Actions.GameActions.NightActions;
using Werewolf.Node.Interfaces;

namespace Werewolf.Node
{
    internal partial class Node : IGameMessageHandler<ArsonistActionResponseMessage>,
        IGameMessageHandler<ChemistActionResponseMessage>,
        IGameMessageHandler<CultistConvertActionResponseMessage>,
        IGameMessageHandler<EatActionResponseMessage>, 
        IGameMessageHandler<EatMoreActionResponseMessage>,
        IGameMessageHandler<GuardActionResponseMessage>,
        IGameMessageHandler<HarlotVisitActionResponseMessage>,
        IGameMessageHandler<CultistHuntActionResponseMessage>,
        IGameMessageHandler<SeeActionResponseMessage>,
        IGameMessageHandler<SerialKillerActionResponseMessage>,
        IGameMessageHandler<SnowWolfFreezeActionResponseMessage>,
        IGameMessageHandler<ThiefActionResponseMessage>
    {
        public Task ProcessMessage(ArsonistActionResponseMessage callback, Game game)
        {
            return game.ArsonistBurn(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(ChemistActionResponseMessage callback, Game game)
        {
            return game.Chemist(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(CultistConvertActionResponseMessage callback, Game game)
        {
            return game.CultistConvert(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(CultistHuntActionResponseMessage callback, Game game)
        {
            return game.CultistHunt(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(EatActionResponseMessage callback, Game game)
        {
            return game.Eat(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(EatMoreActionResponseMessage callback, Game game)
        {
            return game.EatMore(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(GuardActionResponseMessage callback, Game game)
        {
            return game.GuardianAngelGuard(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(HarlotVisitActionResponseMessage callback, Game game)
        {
            return game.HarlotVisit(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(SeeActionResponseMessage callback, Game game)
        {
            return game.See(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(SerialKillerActionResponseMessage callback, Game game)
        {
            return game.SerialKiller(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(SnowWolfFreezeActionResponseMessage callback, Game game)
        {
            return game.SnowWolfFreeze(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(ThiefActionResponseMessage callback, Game game)
        {
            return game.Thief(game.RehydrateActionResponse(callback));
        }
    }
}
