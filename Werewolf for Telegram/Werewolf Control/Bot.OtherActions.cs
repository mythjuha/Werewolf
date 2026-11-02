using System.Threading.Tasks;
using Shared.Commands.Actions.GameActions;
using Shared.Interfaces;

namespace Werewolf_Control
{
    internal partial class Bot: IGameCommandListener<LynchActionResponse>,
        IGameCommandListener<CupidFirstPickActionResponse>,
        IGameCommandListener<CupidSecondPickActionResponse>,
        IGameCommandListener<DoppelgangerActionResponse>,
        IGameCommandListener<MayorRevealActionResponse>,
        IGameCommandListener<PacifistPeaceActionResponse>,
        IGameCommandListener<WildChildRoleModelActionResponse>
    {
        public Task ProcessCommand(LynchActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(CupidFirstPickActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(CupidSecondPickActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(DoppelgangerActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(MayorRevealActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(PacifistPeaceActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }

        public Task ProcessCommand(WildChildRoleModelActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetCallback());
        }
    }
}
