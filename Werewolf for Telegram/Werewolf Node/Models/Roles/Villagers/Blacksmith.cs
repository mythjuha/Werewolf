using Database;
using Shared.Commands.Actions.GameActions.DayActions;
using Shared.Enumerations;
using Shared.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Werewolf_Node.Enumerations;
using Werewolf_Node.Extensions;

namespace Werewolf_Node.Models.Roles.Villagers
{
    internal class Blacksmith : PlayerRole
    {
        internal override IRole RoleValue => IRole.Blacksmith;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => Roles.DayActionOrder.Blacksmith;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendDayAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (currentPlayer.HasUsedAbility)
                return;

            var blacksmithMessage = await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SpreadDust"))
            {
                Actions = [new BlacksmithActionRequest(game.GetLocaleString("Yes"))
                        {
                            Parameters = [game.Channel.Id, "yes"]
                        },
                        new BlacksmithActionRequest(game.GetLocaleString("No"))
                        {
                            Parameters = [game.Channel.Id, null]
                        }]
            });

            currentPlayer.CurrentQuestion = new QuestionAsked(blacksmithMessage);
        }

        internal override async Task PerformDayAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (currentPlayer.IsDead)
                return;

            if (game.SandmanSleep && game.SilverSpread)
                await game.AddAchievement(currentPlayer, AchievementsReworked.WastedSilver);
        }
    }
}
