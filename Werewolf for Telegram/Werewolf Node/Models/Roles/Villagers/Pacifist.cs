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
    internal class Pacifist : PlayerRole
    {
        internal override IRole RoleValue => IRole.Pacifist;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendFirstDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {            
            var pacifistMessage = await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("AskPacifist"))
            {
                Actions = [new PacifistPeaceActionRequest(game.GetLocaleString("Peace"))
                        {
                            Parameters = [game.Channel.Id, "peace"]
                        }]
            });

            //pacifist.CurrentAction = new QuestionAsked(pacifistMessage); // Do not set the reveal request as current action. The player can use this button whenever he wishes
        }
    }
}
