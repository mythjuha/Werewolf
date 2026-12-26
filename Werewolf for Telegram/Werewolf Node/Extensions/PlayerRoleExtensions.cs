using Werewolf.Commands;
using Werewolf.Commands.Actions.GameActions.NightActions;
using Werewolf.Enumerations;
using Werewolf.Helpers;
using Werewolf.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Werewolf.Node.Helpers;
using Werewolf.Node.Models;
using Werewolf.Node.Models.Roles;
using static Werewolf.Commands.SelectionActionRequest;

namespace Werewolf.Node.Extensions
{
    internal static class PlayerRoleExtensions
    {
        internal static async Task SendBasicQuestion<T>(this PlayerRole role, Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList, String messageKey, Boolean allowSkip = true, Boolean removeSelf = true, Boolean aliveOnly = true) where T : SelectionActionRequest, new()
        {
            var action = new T()
            {
                Options = playerList.Where(o => (!removeSelf || o != currentPlayer) && (!aliveOnly || !o.IsDead)).Select(o => new Option(o.User.PlatformId.ToString(), o.User.Name)).ToList()
            };

            if (allowSkip)
                action.Options.Add(new Option(null, game.GetLocaleString("Skip")));

            var message = await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString(messageKey))
            {
                Actions = [action]
            });

            currentPlayer.CurrentQuestion = new QuestionAsked(message, action);
        }
    }
}
