using Shared.Commands.DevCommands;
using Shared.Helpers;
using System.Threading.Tasks;
using Werewolf_Node.Interfaces;

namespace Werewolf_Node
{
    internal partial class Node :
        IGameMessageHandler<SkipVoteCommandMessage>,
        IGameMessageHandler<KillGameCommandMessage>,
        IGameMessageHandler<LoadLanguageCommandMessage>,
        IGameMessageHandler<StopNodeCommandMessage>
    {
        public Task ProcessMessage(SkipVoteCommandMessage callback, Werewolf game)
        {
            game.SkipVote();
            return Task.CompletedTask;
        }

        public Task ProcessMessage(KillGameCommandMessage callback, Werewolf game)
        {
            return game.Kill();
        }

        public Task ProcessMessage(LoadLanguageCommandMessage callback, Werewolf game)
        {
            if (callback.Reload)
                LanguageHelper.ReloadLang(callback.Language);

            game.LoadLanguage(callback.Language);

            return Task.CompletedTask;
        }

        public Task ProcessMessage(StopNodeCommandMessage callback, Werewolf game)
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
