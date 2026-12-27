using Werewolf.Database;
using Werewolf.Commands.Actions.GameActions.NightActions;
using Werewolf.Enumerations;
using Werewolf.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;
using Werewolf.Node.Helpers;
using Werewolf.Models.Roles.Villagers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class SeerGameRole : GameRole<Seer>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Seer;

        public override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            await this.SendBasicQuestion<SeeActionRequest>(game, currentPlayer, playerList, "AskSee");
        }

        public override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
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
