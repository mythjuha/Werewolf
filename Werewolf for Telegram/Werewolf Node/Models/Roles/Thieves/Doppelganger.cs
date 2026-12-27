using System.Collections.Generic;
using System.Threading.Tasks;

using Werewolf.Commands.Actions.GameActions;
using Werewolf.Node.Extensions;
using Werewolf.Models.Roles.Thieves;

namespace Werewolf.Node.Models.Roles.Thieves
{
    internal class DoppelgangerGameRole : GameRole<Doppelganger>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;

        public override async Task SendFirstNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (game.GameDay != 1)
                return;

            await this.SendBasicQuestion<DoppelgangerActionRequest>(game, currentPlayer, players, "AskDoppelganger", false);
        }
    }
}
