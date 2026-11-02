using Database;
using Shared.Commands.Actions.GameActions.NightActions;
using Shared.Enumerations;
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
    internal class Seer : PlayerRole
    {
        internal override IRole RoleValue => IRole.Seer;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Seer;

        internal override async Task SendNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            await this.SendBasicQuestion<SeeActionRequest>(game, currentPlayer, playerList, "AskSee");
        }

        internal override async Task PerformNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Frozen)
                return;

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            if (target != null)
            {
                var role = target.PlayerRole;

                switch (role)
                {
                    case IRole.Beholder:
                        await game.AddAchievement(currentPlayer, AchievementsReworked.ShouldHaveKnown);
                        break;
                    case IRole.Traitor:
                        role = Random.Shared.Next(100) < 50 ? IRole.Wolf : IRole.Villager;
                        break;
                    case IRole.WolfCub: //seer doesn't see wolf type
                    case IRole.AlphaWolf:
                        role = IRole.Wolf;
                        break;
                    case IRole.WolfMan: //poor wolf man, is just a villager!
                        role = IRole.Wolf;
                        target.Trustworthy = true;
                        break;
                    case IRole.Lycan: //sneaky wuff
                        role = IRole.Villager;
                        break;
                }

                // TODO: Wire up the player.Role.Description and get it from there
                await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SeerSees", target.GetName(), game.GetDescription(role))));
            }
        }
    }
}
