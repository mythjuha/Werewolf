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

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class Harlot : PlayerRole
    {
        internal override IRole RoleValue => IRole.Harlot;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Harlot;

        internal override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            await this.SendBasicQuestion<HarlotVisitActionRequest>(game, currentPlayer, playerList, "AskVisit");
        }

        internal override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Frozen || currentPlayer.Choice <= 0)
                return;

            if (currentPlayer != null && !currentPlayer.Frozen)
            {
                var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

                if (target != null)
                {
                    if (currentPlayer.LoverId == target.PlatformId)
                        await game.AddAchievement(currentPlayer, AchievementsReworked.Affectionate);

                    if (currentPlayer.PlayersVisited.Contains(target.User.PlatformId))
                        currentPlayer.HasRepeatedVisit = true;

                    currentPlayer.PlayersVisited.Add(target.User.PlatformId);
                }
                else
                {
                    currentPlayer.HasStayedHome = true;
                }

                switch (await game.VisitPlayer(currentPlayer, target))
                {
                    case VisitResult.Success:
                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(
                            (target.PlayerRole == IRole.Cultist && Random.Shared.Next(100) < Settings.HarlotDiscoverCultChance) ?
                                game.GetLocaleString("HarlotDiscoverCult", target.GetName()) :
                                game.GetLocaleString("HarlotVisitNonWolf", target.GetName())
                                ));

                        if (!target.IsDead)
                        {
                            await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("HarlotVisitYou")));

                            var chemist = players.FirstOrDefault(x => x.PlayerRole == IRole.Chemist & !x.IsDead);

                            if (chemist != null && chemist.Choice == target.PlatformId && chemist.ChemistFailed)
                                await game.AddAchievement(target, AchievementsReworked.LuckyNight);
                        }
                        break;
                    case VisitResult.VisitorDied:
                        if (!target.Burning)
                        {
                            switch (target.PlayerRole)
                            {
                                case IRole.Wolf:
                                case IRole.AlphaWolf:
                                case IRole.WolfCub:
                                case IRole.Lycan:
                                case IRole.SnowWolf:
                                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("HarlotFuckWolf", target.GetName())));
                                    break;
                                case IRole.SerialKiller:
                                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("HarlotFuckKiller", target.GetName())));
                                    break;
                                case IRole.GraveDigger:
                                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("HarlotFell", target.GetName())));
                                    break;
                            }
                        }

                        break;
                    case VisitResult.AlreadyDead:
                        if (target.DiedLastNight && (RoleHelper.WolfRoles.Contains(target.KilledByRole) || target.KilledByRole == IRole.SerialKiller) && !target.DiedByVisitingKiller && !target.DiedByVisitingVictim)
                        {
                            await game.KillPlayer(currentPlayer, Enumerations.KillMethod.VisitVictim, killer: target, diedByVisitingVictim: true, killedByRole: target.KilledByRole);
                            currentPlayer.RoleModel = target.PlatformId; //store who they visited
                        }
                        else
                        {
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("HarlotVisitNotHome", target.GetName())));
                        }
                        break;
                    case VisitResult.Fail:
                        switch (target.PlayerRole)
                        {
                            case IRole.GraveDigger:
                                await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("HarlotVisitDigger", target.GetName())));
                                break;
                            default:
                                await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("HarlotVisitNotHome", target.GetName())));
                                break;
                        }
                        break;
                }
            }
        }
    }
}
