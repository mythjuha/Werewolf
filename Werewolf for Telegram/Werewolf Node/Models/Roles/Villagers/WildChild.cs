using System.Collections.Generic;
using System.Threading.Tasks;

using Werewolf.Commands.Actions.GameActions;
using Werewolf.Enumerations;
using Werewolf.Models.Roles.Villagers;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class WildChildGameRole : GameRole<WildChild>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;

        public override async Task SendFirstNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            if (game.GameDay != 1)
                return;

            await this.SendBasicQuestion<WildChildRoleModelActionRequest>(game, currentPlayer, playerList, "AskRoleModel", false);
        }
    }
}
