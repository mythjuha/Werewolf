using Werewolf.Database;
using Werewolf.Enumerations;
using Werewolf.Extensions;
using Werewolf.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class Augur : PlayerRole
    {
        internal override IRole RoleValue => IRole.Augur;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Augur;

        internal override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Frozen)
                return;

            if (currentPlayer != null && !currentPlayer.Frozen)
            {
                Boolean isNotInGame(IRole x) => !currentPlayer.SawRoles.Contains(x) && !players.Any(y => (!y.IsDead || y.DiedLastNight) && y.PlayerRole == x);

                game.PossibleRoles.ShuffleList();

                if (game.PossibleRoles.Any(isNotInGame))
                {
                    var roleToSee = game.PossibleRoles.FirstOrDefault(isNotInGame);

                    if (roleToSee == IRole.Seer && players.Any(x => !x.IsDead && x.PlayerRole == IRole.ApprenticeSeer) && !players.Any(x => x.PlayerRole == IRole.Seer && !x.IsDead)) 
                        roleToSee = IRole.ApprenticeSeer;  //replace Seer by AppSeer if they are about to transform

                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("AugurSees", game.GetDescription(roleToSee))));

                    currentPlayer.SawRoles.Add(roleToSee);
                }
                else
                {
                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("AugurSeesNothing")));
                }
            }
        }
    }
}
