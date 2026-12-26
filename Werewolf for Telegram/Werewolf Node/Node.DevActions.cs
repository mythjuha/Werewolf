using Werewolf.Commands.DevCommands;
using Werewolf.Helpers;
using System.Threading.Tasks;
using Werewolf.Node.Interfaces;

namespace Werewolf.Node
{
    internal partial class Node :
        IGameMessageHandler<SkipVoteCommandMessage>,
        IGameMessageHandler<KillGameCommandMessage>,
        IGameMessageHandler<LoadLanguageCommandMessage>,
        IGameMessageHandler<StopNodeCommandMessage>
    {
        public Task ProcessMessage(SkipVoteCommandMessage callback, Game game)
        {
            game.SkipVote();
            return Task.CompletedTask;
        }

        public Task ProcessMessage(KillGameCommandMessage callback, Game game)
        {
            return game.Kill();
        }

        public Task ProcessMessage(LoadLanguageCommandMessage callback, Game game)
        {
            if (callback.Reload)
                LanguageHelper.ReloadLang(callback.Language);

            game.LoadLanguage(callback.Language);

            return Task.CompletedTask;
        }

        public Task ProcessMessage(StopNodeCommandMessage callback, Game game)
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
