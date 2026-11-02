using System.Threading.Tasks;
using Shared.Commands.Actions.GameActions.NightActions;
using Werewolf_Node.Interfaces;

namespace Werewolf_Node
{
    internal partial class Node : IGameCallbackHandler<ArsonistActionResponseCallback>,
        IGameCallbackHandler<ChemistActionResponseCallback>,
        IGameCallbackHandler<CultistConvertActionResponseCallback>,
        IGameCallbackHandler<EatActionResponseCallback>, 
        IGameCallbackHandler<EatMoreActionResponseCallback>,
        IGameCallbackHandler<GuardActionResponseCallback>,
        IGameCallbackHandler<HarlotVisitActionResponseCallback>,
        IGameCallbackHandler<CultistHuntActionResponseCallback>,
        IGameCallbackHandler<SeeActionResponseCallback>,
        IGameCallbackHandler<SerialKillerActionResponseCallback>,
        IGameCallbackHandler<SnowWolfFreezeActionResponseCallback>,
        IGameCallbackHandler<ThiefActionResponseCallback>
    {
        public Task ProcessCallback(ArsonistActionResponseCallback callback, Werewolf game)
        {
            return game.ArsonistBurn(callback);
        }

        public Task ProcessCallback(ChemistActionResponseCallback callback, Werewolf game)
        {
            return game.Chemist(callback);
        }

        public Task ProcessCallback(CultistConvertActionResponseCallback callback, Werewolf game)
        {
            return game.CultistConvert(callback);
        }

        public Task ProcessCallback(CultistHuntActionResponseCallback callback, Werewolf game)
        {
            return game.CultistHunt(callback);
        }

        public Task ProcessCallback(EatActionResponseCallback callback, Werewolf game)
        {
            return game.Eat(callback);
        }

        public Task ProcessCallback(EatMoreActionResponseCallback callback, Werewolf game)
        {
            return game.EatMore(callback);
        }

        public Task ProcessCallback(GuardActionResponseCallback callback, Werewolf game)
        {
            return game.GuardianAngelGuard(callback);
        }

        public Task ProcessCallback(HarlotVisitActionResponseCallback callback, Werewolf game)
        {
            return game.HarlotVisit(callback);
        }

        public Task ProcessCallback(SeeActionResponseCallback callback, Werewolf game)
        {
            return game.See(callback);
        }

        public Task ProcessCallback(SerialKillerActionResponseCallback callback, Werewolf game)
        {
            return game.SerialKiller(callback);
        }

        public Task ProcessCallback(SnowWolfFreezeActionResponseCallback callback, Werewolf game)
        {
            return game.SnowWolfFreeze(callback);
        }

        public Task ProcessCallback(ThiefActionResponseCallback callback, Werewolf game)
        {
            return game.Thief(callback);
        }
    }
}
