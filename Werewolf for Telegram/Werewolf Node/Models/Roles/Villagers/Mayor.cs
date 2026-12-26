using Werewolf.Database;
using Werewolf.Commands.Actions.GameActions;
using Werewolf.Enumerations;
using Werewolf.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class Mayor : PlayerRole
    {
        internal override IRole RoleValue => IRole.Mayor;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendFirstDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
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
