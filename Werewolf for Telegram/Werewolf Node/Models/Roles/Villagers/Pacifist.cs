using Werewolf.Commands.Actions.GameActions;
using Werewolf.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Werewolf.Node.Extensions;
using Werewolf.Models.Roles.Villagers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class PacifistGameRole : GameRole<Pacifist>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;

        public override async Task SendFirstDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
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
