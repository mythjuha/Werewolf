using System.Threading.Tasks;
using Shared.Commands.Actions.GameActions.NightActions;
using Shared.Interfaces;

namespace Werewolf_Control
{
    internal partial class Bot: IGameCommandListener<ArsonistActionResponse>,
        IGameCommandListener<ChemistActionResponse>,
        IGameCommandListener<CultistConvertActionResponse>,
        IGameCommandListener<EatActionResponse>,
        IGameCommandListener<EatMoreActionResponse>,
        IGameCommandListener<GuardActionResponse>,
        IGameCommandListener<HarlotVisitActionResponse>,
        IGameCommandListener<CultistHuntActionResponse>,
        IGameCommandListener<SeeActionResponse>,
        IGameCommandListener<SerialKillerActionResponse>,
        IGameCommandListener<SnowWolfFreezeActionResponse>,
        IGameCommandListener<ThiefActionResponse>
    {
		public Task ProcessCommand(ArsonistActionResponse command, IGamePlatform platform)
		{
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(ChemistActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(CultistConvertActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(EatActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(EatMoreActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(GuardActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(HarlotVisitActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(CultistHuntActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(SeeActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(SerialKillerActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(SnowWolfFreezeActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(ThiefActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }
    }
}
