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
    internal class Pacifist : PlayerRole
    {
        internal override IRole RoleValue => IRole.Pacifist;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendFirstDayAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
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
