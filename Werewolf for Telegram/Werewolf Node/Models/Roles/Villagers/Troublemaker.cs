using Werewolf.Commands.Actions.GameActions.DayActions;
using Werewolf.Enumerations;
using Werewolf.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class Troublemaker : PlayerRole
    {
        internal override IRole RoleValue => IRole.Troublemaker;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (currentPlayer.HasUsedAbility)
                return;

            var troublemakerMessage = await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("AskTroublemaker"))
            {
                Actions = [new TroubleMakerActionRequest(game.GetLocaleString("Yes"))
                        {
                            Parameters = [game.Channel.Id, "yes"]
                        },
                        new TroubleMakerActionRequest(game.GetLocaleString("No"))
                        {
                            Parameters = [game.Channel.Id, null]
                        }]
            });

            currentPlayer.CurrentQuestion = new QuestionAsked(troublemakerMessage);
        }
    }
}
