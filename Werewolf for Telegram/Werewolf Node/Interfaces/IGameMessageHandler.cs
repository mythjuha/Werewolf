using Werewolf.Commands;

namespace Werewolf.Node.Interfaces
{
    internal interface INodeMessageHandler<T> where T : NodeCommandMessage
    {
        public System.Threading.Tasks.Task ProcessMessage(T callback);
    }

    internal interface IGameMessageHandler<T> where T : NodeCommandMessage
    {
        public System.Threading.Tasks.Task ProcessMessage(T callback, Game game);
    }
}
