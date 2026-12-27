using Werewolf.Database;
using Werewolf.Commands.Actions.GameActions.NightActions;
using Werewolf.Enumerations;
using Werewolf.Extensions;
using Werewolf.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;
using Werewolf.Node.Helpers;
using Werewolf.Models.Roles.Villagers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class OracleGameRole : GameRole<Oracle>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Oracle;

        public override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            await this.SendBasicQuestion<SeeActionRequest>(game, currentPlayer, playerList, "AskSee");
        }

        public override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Frozen || currentPlayer.Choice <= 0)
                return;

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            if (target != null)
            {
                var possibleRoles = players.Where(x => !x.IsDead && x.PlatformId != currentPlayer.PlatformId && x.PlayerRole != target.PlayerRole).Select(x => x.PlayerRole).ToList();

                possibleRoles.ShuffleList();
                possibleRoles.ShuffleList();

                if (possibleRoles.Any())
                    await currentPlayer.User.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("NegSeerSees", target.GetName(), game.GetDescription(possibleRoles[0]))));                
                else
                    await game.AddAchievement(currentPlayer, AchievementsReworked.NowImBlind);                
            }
        }
    }
}
