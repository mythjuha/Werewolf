using Shared.Commands;

namespace Werewolf_Node.Interfaces
{
    internal interface INodeMessageHandler<T> where T : NodeCommandMessage
    {
        public System.Threading.Tasks.Task ProcessMessage(T callback);
    }

    internal interface IGameMessageHandler<T> where T : NodeCommandMessage
    {
        public System.Threading.Tasks.Task ProcessMessage(T callback, Werewolf game);
    }
}
