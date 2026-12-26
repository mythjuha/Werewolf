using Werewolf.Database;
using Werewolf.Commands.Actions.GameActions.NightActions;
using Werewolf.Enumerations;
using Werewolf.Helpers;
using Werewolf.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;
using Werewolf.Node.Helpers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class GuardianAngel : PlayerRole
    {
        internal override IRole RoleValue => IRole.GuardianAngel;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.GuardianAngel;

        internal override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            await this.SendBasicQuestion<GuardActionRequest>(game, currentPlayer, playerList, "AskGuard");
        }

        internal override async Task NightInitialization(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Choice <= 0)
                return;

            nightData.GuardianAngel = currentPlayer;
        }

        internal override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            // Only notifies the GA about the impact of his actions, and cleans kerosene. Everything else is handled in the attacker's regions.

            if (currentPlayer.Frozen || (currentPlayer.IsDead && !currentPlayer.DiedLastNight))
                return; // if the GA died in the current night, their save still happens, so tell them!

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            switch (await game.VisitPlayer(currentPlayer, target))
            {
                case VisitResult.AlreadyDead: // The person might have been saved by GA (from wolves/sk/etc.) but then still have died to chemist (or others?)
                case VisitResult.Success:
                    if (RoleHelper.WolfRoles.Contains(target.PlayerRole) && !target.WasSavedLastNight)
                        currentPlayer.GAGuardWolfCount++;

                    bool cleanedDoused = false;

                    if (target.WasSavedLastNight)
                    {
                        var arsonist = players.FirstOrDefault(x => x.PlayerRole == IRole.Arsonist);

                        if (target.Doused && arsonist?.Choice == -2) // they were saved from burning
                        {
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("GuardSavedFromFire", target.GetName())));
                            await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("GuardSavedYouFromFire")));

                            target.Doused = false;
                        }
                        else
                        {
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("GuardSaved", target.GetName())));
                            await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("GuardSavedYou")));
                        }
                    }
                    else if (target.Doused)
                    {
                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("CleanDoused", target.GetName())));

                        target.Doused = false;
                        cleanedDoused = true;
                        currentPlayer.HasCleanedDoused++;

                        if (currentPlayer.HasCleanedDoused == 3)
                            await game.AddAchievement(currentPlayer, AchievementsReworked.Firefighter);
                    }

                    if (!target.WasSavedLastNight && !target.DiedLastNight && !cleanedDoused) //only send if save wasn't attacked
                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("GuardNoAttack", target.GetName())));

                    break;
                case VisitResult.Fail:
                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("GuardEmptyHouse", target.GetName())));
                    break;
                case VisitResult.VisitorDied:
                    switch (target.PlayerRole)
                    {
                        case IRole.AlphaWolf:
                        case IRole.WolfCub:
                        case IRole.Wolf:
                        case IRole.Lycan:
                        case IRole.SnowWolf:
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("GuardWolf")));
                            break;
                        case IRole.SerialKiller:
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("GuardKiller")));
                            break;
                        case IRole.GraveDigger:
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("GAFell", target.GetName())));
                            break;
                    }
                    break;
            }
        }
    }
}
