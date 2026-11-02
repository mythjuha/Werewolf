using System.Collections.Generic;
using System.Threading.Tasks;

using Shared.Commands.Actions.GameActions;
using Shared.Enumerations;

using Werewolf_Node.Enumerations;
using Werewolf_Node.Extensions;

namespace Werewolf_Node.Models.Roles.Villagers
{
    internal class WildChild : PlayerRole
    {
        internal override IRole RoleValue => IRole.WildChild;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendFirstNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            if (game.GameDay != 1)
                return;

            await this.SendBasicQuestion<WildChildRoleModelActionRequest>(game, currentPlayer, playerList, "AskRoleModel", false);
        }
    }
}
