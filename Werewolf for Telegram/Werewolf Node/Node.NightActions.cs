using System.Threading.Tasks;
using Shared.Commands.Actions.GameActions.NightActions;
using Werewolf_Node.Interfaces;

namespace Werewolf_Node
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
        public Task ProcessMessage(ArsonistActionResponseMessage callback, Werewolf game)
        {
            return game.ArsonistBurn(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(ChemistActionResponseMessage callback, Werewolf game)
        {
            return game.Chemist(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(CultistConvertActionResponseMessage callback, Werewolf game)
        {
            return game.CultistConvert(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(CultistHuntActionResponseMessage callback, Werewolf game)
        {
            return game.CultistHunt(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(EatActionResponseMessage callback, Werewolf game)
        {
            return game.Eat(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(EatMoreActionResponseMessage callback, Werewolf game)
        {
            return game.EatMore(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(GuardActionResponseMessage callback, Werewolf game)
        {
            return game.GuardianAngelGuard(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(HarlotVisitActionResponseMessage callback, Werewolf game)
        {
            return game.HarlotVisit(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(SeeActionResponseMessage callback, Werewolf game)
        {
            return game.See(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(SerialKillerActionResponseMessage callback, Werewolf game)
        {
            return game.SerialKiller(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(SnowWolfFreezeActionResponseMessage callback, Werewolf game)
        {
            return game.SnowWolfFreeze(game.RehydrateActionResponse(callback));
        }

        public Task ProcessMessage(ThiefActionResponseMessage callback, Werewolf game)
        {
            return game.Thief(game.RehydrateActionResponse(callback));
        }
    }
}
