using Shared.Commands.Actions.GameActions.DayActions;
using Shared.Enumerations;
using Shared.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Werewolf_Node.Enumerations;
using Werewolf_Node.Extensions;

namespace Werewolf_Node.Models.Roles.Villagers
{
    internal class Troublemaker : PlayerRole
    {
        internal override IRole RoleValue => IRole.Troublemaker;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendDayAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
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
