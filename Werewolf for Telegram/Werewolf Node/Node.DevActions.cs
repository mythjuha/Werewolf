using Shared.Commands.DevCommands;
using Shared.Helpers;
using System.Threading.Tasks;
using Werewolf_Node.Interfaces;

namespace Werewolf_Node
{
    internal partial class Node :
        IGameCallbackHandler<SkipVoteCommandCallback>,
        IGameCallbackHandler<KillGameCommandCallback>,
        IGameCallbackHandler<LoadLanguageCommandCallback>,
        IGameCallbackHandler<StopNodeCommandCallback>
    {
        public Task ProcessCallback(SkipVoteCommandCallback callback, Werewolf game)
        {
            game.SkipVote();
            return Task.CompletedTask;
        }

        public Task ProcessCallback(KillGameCommandCallback callback, Werewolf game)
        {
            return game.Kill();
        }

        public Task ProcessCallback(LoadLanguageCommandCallback callback, Werewolf game)
        {
            if (callback.Reload)
                LanguageHelper.ReloadLang(callback.Language);

            game.LoadLanguage(callback.Language);

            return Task.CompletedTask;
        }

        public Task ProcessCallback(StopNodeCommandCallback callback, Werewolf game)
        {
            IsShuttingDown = true;

            if (callback.Kill)
            {
                //force kill
                System.Environment.Exit(1);
            }

            return Task.CompletedTask;
        }
    }
}
