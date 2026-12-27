using System.Collections.Generic;
using System.Threading.Tasks;

using Werewolf.Commands.Actions.GameActions;
using Werewolf.Models.Roles.Villagers;
using Werewolf.Node.Extensions;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class CupidGameRole : GameRole<Cupid>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;

        public override async Task SendFirstNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (game.GameDay != 1)
                return;

            await this.SendBasicQuestion<CupidFirstPickActionRequest>(game, currentPlayer, players, "AskCupid1", false, false);
        }
    }
}
