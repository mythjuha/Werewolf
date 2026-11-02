using Database;
using Shared.Commands.Actions.GameActions;
using Shared.Enumerations;
using Shared.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Werewolf_Node.Enumerations;
using Werewolf_Node.Extensions;

namespace Werewolf_Node.Models.Roles.Villagers
{
    internal class Mayor : PlayerRole
    {
        internal override IRole RoleValue => IRole.Mayor;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendFirstDayAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            var mayorMessage = await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("AskMayor"))
            {
                Actions = [new MayorRevealActionRequest(game.GetLocaleString("Reveal"))
                        {
                            Parameters = [game.Channel.Id, "reveal"]
                        }]
            });

            //mayor.CurrentAction = new QuestionAsked(mayorMessage); // Do not set the reveal request as current action. The player can use this button whenever he wishes
        }
    }
}
