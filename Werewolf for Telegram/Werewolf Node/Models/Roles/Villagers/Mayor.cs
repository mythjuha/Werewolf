using Werewolf.Commands.Actions.GameActions;
using Werewolf.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Werewolf.Node.Extensions;
using Werewolf.Models.Roles.Villagers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class MayorGameRole : GameRole<Mayor>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;

        public override async Task SendFirstDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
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
