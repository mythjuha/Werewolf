using Werewolf.Commands;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Werewolf.Interfaces
{
    public interface IGameCommandListener<T> where T : GameCommand
    {
        public Task ProcessCommand(T command, IGamePlatform platform);
    }
}
