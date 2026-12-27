using Werewolf.Database;
using Werewolf.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf.Node.Extensions;
using Werewolf.Node.Helpers;
using Werewolf.Models.Roles.Villagers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class GraveDiggerGameRole : GameRole<GraveDigger>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => Roles.NightActionOrder.GraveDigger;

        public override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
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
