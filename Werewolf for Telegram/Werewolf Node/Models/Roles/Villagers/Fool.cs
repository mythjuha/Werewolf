using Shared.Commands.Actions.GameActions.NightActions;
using Shared.Enumerations;
using Shared.Extensions;
using Shared.Helpers;
using Shared.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf_Node.Enumerations;
using Werewolf_Node.Extensions;
using Werewolf_Node.Helpers;

namespace Werewolf_Node.Models.Roles.Villagers
{
    internal class Fool : PlayerRole
    {
        internal override IRole RoleValue => IRole.Fool;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Fool;

        internal override async Task SendNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            await this.SendBasicQuestion<SeeActionRequest>(game, currentPlayer, playerList, "AskSee");
        }

        internal override async Task PerformNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Frozen || currentPlayer.Choice <= 0)
                return;

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            if (target != null)
            {
                var possibleRoles = players.Where(x => !x.IsDead && x.PlatformId != currentPlayer.PlatformId && x.PlayerRole != IRole.Seer).Select(x => x.PlayerRole).ToList();

                possibleRoles.ShuffleList();
                possibleRoles.ShuffleList();

                if (possibleRoles.Any())
                {
                    //don't see wolf type!
                    if (RoleHelper.WolfRoles.Contains(possibleRoles[0]))
                        possibleRoles[0] = IRole.Wolf;

                    //check if it's accurate
                    try
                    {
                        if (possibleRoles[0] == target.PlayerRole || (possibleRoles[0] == IRole.Wolf && RoleHelper.WolfRoles.Contains(target.PlayerRole)))
                            currentPlayer.FoolCorrectSeeCount++;
                        if (possibleRoles[0] == IRole.Beholder && target.PlayerRole == IRole.Beholder)
                            currentPlayer.FoolCorrectlySeenBH = true;
                        if (new[] { IRole.WolfMan, IRole.Traitor }.Contains(possibleRoles[0]))
                            currentPlayer.HasSeenImpossible = true;
                    }
                    catch
                    {
                        // ignored
                    }

                    await currentPlayer.User.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SeerSees", target.GetName(), game.GetDescription(possibleRoles[0]))));
                }
            }
        }
    }
}
