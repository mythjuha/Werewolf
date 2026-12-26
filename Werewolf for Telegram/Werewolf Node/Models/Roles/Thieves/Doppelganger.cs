using Werewolf.Commands.Actions.GameActions;
using Werewolf.Enumerations;
using System.Collections.Generic;
using System.Threading.Tasks;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;

namespace Werewolf.Node.Models.Roles.Thieves
{
    internal class Doppelganger : PlayerRole
    {
        internal override IRole RoleValue => IRole.Doppelgänger;
        internal override Team Team { get; set; } = Team.Thief;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendFirstNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (game.GameDay != 1)
                return;

            await this.SendBasicQuestion<DoppelgangerActionRequest>(game, currentPlayer, players, "AskDoppelganger", false);
        }
    }
}
