using Werewolf.Database;
using Werewolf.Commands.Actions.GameActions.NightActions;
using Werewolf.Enumerations;
using Werewolf.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;
using Werewolf.Node.Helpers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class CultistHunter : PlayerRole
    {
        internal override IRole RoleValue => IRole.CultistHunter;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.CultistHunter;

        internal override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            await this.SendBasicQuestion<CultistHuntActionRequest>(game, currentPlayer, playerList, "AskHunt");
        }

        internal override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if ( currentPlayer.Frozen || currentPlayer.Choice <= 0) //currentPlayer.IsDead // Why are we ignoring IsDead here?
                return;

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            // if ch died, everything will already be handled
            switch (await game.VisitPlayer(currentPlayer, target))
            {
                case VisitResult.Success:
                    if (target.PlayerRole == IRole.Cultist)
                    {
                        // Send(this.GetLocaleString("HunterFindCultist", hunted.GetName()), hunter.Id);
                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("HunterFindCultist", target.GetName())));
                        // Send(this.GetLocaleString("CHHuntedYou"), hunted.Id);
                        await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("CHHuntedYou")));
                        await game.KillPlayer(target, Enumerations.KillMethod.Hunt, killer: currentPlayer);
                        currentPlayer.CHHuntedCultCount++;
                    }
                    else
                    {
                        goto fail;
                    }
                    break;
                case VisitResult.Fail:
                fail:
                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("HunterFailedToFind", target.GetName())));
                    break;
                case VisitResult.AlreadyDead:
                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("HunterVisitDead", target.GetName())));
                    break;
            }
        }
    }
}
