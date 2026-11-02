using Shared.Commands;
using Shared.Commands.Actions.GameActions.NightActions;
using Shared.Enumerations;
using Shared.Helpers;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Werewolf_Node.Helpers;
using Werewolf_Node.Models;
using Werewolf_Node.Models.Roles;
using static Shared.Commands.SelectionActionRequest;

namespace Werewolf_Node.Extensions
{
    internal static class PlayerRoleExtensions
    {
        internal static async Task SendBasicQuestion<T>(this PlayerRole role, Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList, String messageKey, Boolean allowSkip = true, Boolean removeSelf = true, Boolean aliveOnly = true) where T : SelectionActionRequest, new()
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
