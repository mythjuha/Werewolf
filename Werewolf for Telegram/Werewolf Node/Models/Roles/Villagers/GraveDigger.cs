using Database;
using Shared.Enumerations;
using Shared.Helpers;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf_Node.Enumerations;
using Werewolf_Node.Extensions;
using Werewolf_Node.Helpers;

namespace Werewolf_Node.Models.Roles.Villagers
{
    internal class GraveDigger : PlayerRole
    {
        internal override IRole RoleValue => IRole.GraveDigger;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.GraveDigger;

        internal override async Task SendNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            var diedSinceLastGrave = playerList.Where(x => x.IsDead && x.TimeDied > game.LastGrave && !x.DiedByFleeOrIdle).ToList();

            game.SecondLastGrave = game.LastGrave;
            game.LastGrave = DateTime.Now;
            currentPlayer.DugGravesLastNight = diedSinceLastGrave.Count;
            currentPlayer.Choice = -1;

            if (diedSinceLastGrave.Count < 1)
            {
                // Send(GetLocaleString("DigNoGraves"), player.Id);
                await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("DigNoGraves")));
            }
            else
            {
                string playersDead = string.Join(game.GetLocaleString("And"), diedSinceLastGrave.Select(x => x.GetName()));
                // Send(GetLocaleString("DigGraves", playersDead), player.Id);
                await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("DigGraves", playersDead)));
            }
        }
    }
}
