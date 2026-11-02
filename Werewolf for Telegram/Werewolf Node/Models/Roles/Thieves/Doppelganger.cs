using Shared.Commands.Actions.GameActions;
using Shared.Enumerations;
using System.Collections.Generic;
using System.Threading.Tasks;
using Werewolf_Node.Enumerations;
using Werewolf_Node.Extensions;

namespace Werewolf_Node.Models.Roles.Thieves
{
    internal class Doppelganger : PlayerRole
    {
        internal override IRole RoleValue => IRole.Doppelgänger;
        internal override Team Team { get; set; } = Team.Thief;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendFirstNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (game.GameDay != 1)
                return;

            await this.SendBasicQuestion<DoppelgangerActionRequest>(game, currentPlayer, players, "AskDoppelganger", false);
        }
    }
}
