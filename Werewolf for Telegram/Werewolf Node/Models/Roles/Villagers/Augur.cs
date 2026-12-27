using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Werewolf.Enumerations;
using Werewolf.Extensions;
using Werewolf.Interfaces;

using Werewolf.Node.Extensions;
using Werewolf.Models.Roles.Villagers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class AugurGameRole : GameRole<Augur>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Augur;

        public override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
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
