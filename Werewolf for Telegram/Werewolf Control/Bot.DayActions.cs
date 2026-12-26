using System.Threading.Tasks;
using Werewolf.Commands.Actions.GameActions.DayActions;
using Werewolf.Interfaces;

namespace Werewolf.Control
{
    internal partial class Bot:
        IGameCommandListener<BlackSmithActionResponse>,
        IGameCommandListener<ChefActionResponse>,
        IGameCommandListener<DetectiveActionResponse>,
        IGameCommandListener<GunnerActionResponse>,
        IGameCommandListener<PumpkinActionResponse>,
        IGameCommandListener<SandmanActionResponse>,
        IGameCommandListener<TroubleMakerActionResponse>
    {
        public Task ProcessCommand(BlackSmithActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(ChefActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(DetectiveActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(GunnerActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(PumpkinActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(SandmanActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(TroubleMakerActionResponse command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }
    }
}
