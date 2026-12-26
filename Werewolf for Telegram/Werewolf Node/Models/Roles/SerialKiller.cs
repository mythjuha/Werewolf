using Werewolf.Database;
using Werewolf.Commands.Actions.GameActions.NightActions;
using Werewolf.Enumerations;
using Werewolf.Helpers;
using Werewolf.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;
using Werewolf.Node.Helpers;

namespace Werewolf.Node.Models.Roles
{
    internal class SerialKiller : PlayerRole
    {
        internal override IRole RoleValue => IRole.SerialKiller;
        internal override Team Team { get; set; } = Team.SerialKiller;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.SerialKiller;

        internal override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            await this.SendBasicQuestion<SerialKillerActionRequest>(game, currentPlayer, playerList, "AskKill");
        }

        internal override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Frozen || currentPlayer.Choice <= 0)
                return;

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            if (target == null)
                return;

            switch (await game.VisitPlayer(currentPlayer, target))
            {
                // otherwise player is already dead
                case VisitResult.Success:
                    IPlayer oldSkilled = null;

                    if (currentPlayer.StumbledGrave > 0 && currentPlayer.StumbledGrave + 1 == game.GameDay && Random.Shared.Next(100) < 50)
                    {
                        oldSkilled = target;
                        target = players.Where(x => x.PlayerRole != IRole.SerialKiller && !x.IsDead).ElementAt(Random.Shared.Next(players.Count(x => x.PlayerRole != IRole.SerialKiller && !x.IsDead)));

                        await game.VisitPlayer(currentPlayer, target);

                        await currentPlayer.User.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("KillerRandomKill", oldSkilled.GetName(), target.GetName())));
                    }

                    if (nightData.GuardianAngel?.Choice == target.PlatformId && target.PlayerRole != IRole.Harlot) //GA doesn't find Harlot at home, therefore can't protect them
                    {
                        if (oldSkilled == null)
                        {
                            await currentPlayer.User.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("GuardBlockedKiller", target.GetName())));
                        }
                        else
                        {
                            await currentPlayer.User.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("GuardBlockedRandomKiller", target.GetName())));
                            await game.AddAchievement(currentPlayer, AchievementsReworked.ReallyBadLuck);
                        }

                        target.WasSavedLastNight = true;
                    }
                    else
                    {
                        await game.KillPlayer(target, Enumerations.KillMethod.SerialKilled, killer: currentPlayer);

                        if (RoleHelper.WolfRoles.Contains(target.PlayerRole) || target.PlayerRole == IRole.SnowWolf)
                            currentPlayer.SerialKilledWolvesCount++;

                        await target.User.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("SerialKillerKilledYou")) { ImageUrl = game.GetRandomImage(game.SKKilled), ShowPreview = false });
                    }

                    break;
            }

            var gd = players.FirstOrDefault(x => x.PlayerRole == IRole.GraveDigger && !x.IsDead && x.DugGravesLastNight > 0);

            if (gd != null)
            {
                //give sk a chance to spot and kill grave digger
                var spotChance = (20 + (30 - (30 * Math.Pow(0.5, gd.DugGravesLastNight - 1)))) / 2;

                if (Random.Shared.Next(100) < spotChance)
                {
                    await game.KillPlayer(gd, Enumerations.KillMethod.Spotted, killer: currentPlayer, diedByVisitingKiller: true);
                    await currentPlayer.User.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SerialKillerSpotted", gd.GetName())));
                    await gd.User.Platform.SendMessageToUser(gd.User, new GameMessage(game.GetLocaleString("SerialKillerSpottedYou")) { ImageUrl = game.GetRandomImage(game.SKKilled), ShowPreview = false });
                }
            }
        }
    }
}
