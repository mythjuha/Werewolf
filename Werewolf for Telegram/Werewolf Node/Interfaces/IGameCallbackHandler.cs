using Shared.Commands;

namespace Werewolf_Node.Interfaces
{
    internal interface INodeCallbackHandler<T> where T : NodeCallback
    {
        public System.Threading.Tasks.Task ProcessCallback(T callback);
    }

    internal interface IGameCallbackHandler<T> where T : NodeCallback
    {
        public System.Threading.Tasks.Task ProcessCallback(T callback, Werewolf game);
    }
}
