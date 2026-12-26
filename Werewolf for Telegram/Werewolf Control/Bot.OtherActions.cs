using System.Threading.Tasks;
using Werewolf.Commands.Actions.GameActions;
using Werewolf.Interfaces;

namespace Werewolf.Control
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
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(CupidFirstPickActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(CupidSecondPickActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(DoppelgangerActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(MayorRevealActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(PacifistPeaceActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(WildChildRoleModelActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }
    }
}
