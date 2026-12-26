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

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class Oracle : PlayerRole
    {
        internal override IRole RoleValue => IRole.Oracle;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Oracle;

        internal override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            await this.SendBasicQuestion<SeeActionRequest>(game, currentPlayer, playerList, "AskSee");
        }

        internal override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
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
