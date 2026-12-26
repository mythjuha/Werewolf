using System.Collections.Generic;
using System.Threading.Tasks;

using Werewolf.Commands.Actions.GameActions;
using Werewolf.Enumerations;

using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class WildChild : PlayerRole
    {
        internal override IRole RoleValue => IRole.WildChild;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendFirstNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            if (game.GameDay != 1)
                return;

            await this.SendBasicQuestion<WildChildRoleModelActionRequest>(game, currentPlayer, playerList, "AskRoleModel", false);
        }
    }
}
