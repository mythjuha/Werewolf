using Shared.Commands.Actions.GameActions.NightActions;
using Shared.Enumerations;
using Shared.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf_Node.Enumerations;
using Werewolf_Node.Extensions;
using Werewolf_Node.Helpers;

namespace Werewolf_Node.Models.Roles.Wolves
{
    internal class Sorcerer : PlayerRole
    {
        internal override IRole RoleValue => IRole.Sorcerer;
        internal override Team Team { get; set; } = Team.Wolf;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Sorcerer;

        internal override async Task SendNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            await this.SendBasicQuestion<SeeActionRequest>(game, currentPlayer, playerList, "AskSee");
        }

        internal override async Task PerformNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Frozen || currentPlayer.Choice <= 0)
                return;

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            if (target != null)
            {
                var role = target.PlayerRole;

                switch (role)
                {
                    case IRole.AlphaWolf:
                    case IRole.Wolf:
                    case IRole.WolfCub:
                        await currentPlayer.User.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SeerSees", target.GetName(), game.GetDescription(IRole.Wolf))));
                        break;
                    case IRole.Seer:
                        await currentPlayer.User.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SeerSees", target.GetName(), game.GetDescription(IRole.Seer))));
                        break;
                    case IRole.SnowWolf:
                        await currentPlayer.User.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SeerSees", target.GetName(), game.GetDescription(IRole.SnowWolf))));
                        break;
                    default:
                        await currentPlayer.User.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SorcererOther", target.GetName())));
                        break;
                }
            }            
        }
    }
}
