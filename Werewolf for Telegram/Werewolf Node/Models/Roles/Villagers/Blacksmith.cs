using System.Collections.Generic;
using System.Threading.Tasks;

using Werewolf.Database;
using Werewolf.Commands.Actions.GameActions.DayActions;
using Werewolf.Interfaces;

using Werewolf.Node.Extensions;
using Werewolf.Models.Roles.Villagers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class BlacksmithGameRole : GameRole<Blacksmith>
    {
        public override DayActionOrder? DayActionOrder => Roles.DayActionOrder.Blacksmith;
        public override NightActionOrder? NightActionOrder => null;

        public override async Task SendDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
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

        public override async Task PerformDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (currentPlayer.IsDead)
                return;

            if (game.SandmanSleep && game.SilverSpread)
                await game.AddAchievement(currentPlayer, AchievementsReworked.WastedSilver);
        }
    }
}
