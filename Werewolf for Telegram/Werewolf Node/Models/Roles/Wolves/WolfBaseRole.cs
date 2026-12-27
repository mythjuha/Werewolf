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
using static Werewolf.Commands.SelectionActionRequest;
using Werewolf.Models;

namespace Werewolf.Node.Models.Roles.Wolves
{
    internal abstract class WolfBaseRole<T> : GameRole<T> 
        where T : PlayerRole, new()
    {
        public override String GetRoleInfo(Game game)
        {
            var msg = base.GetRoleInfo(game);

            var wolves = game.Players?.Where(x => !x.IsDead && (RoleHelper.WolfRoles.Contains(x.PlayerRole) || x.PlayerRole == IRole.SnowWolf));
            
            if (wolves?.Count() > 1)
            {
                if (wolves.Any(x => x.PlayerRole == IRole.SnowWolf))
                {
                    msg += " " + LanguageHelper.GetLocaleString("WolfPackSnowList", game.Language, game.FallbackLanguage,
                        wolves.Where(x => RoleHelper.WolfRoles.Contains(x.PlayerRole)).Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next),
                        wolves.First(x => x.PlayerRole == IRole.SnowWolf).GetName());
                }
                else
                {
                    msg += " " + LanguageHelper.GetLocaleString("WolfPackList", game.Language, game.FallbackLanguage,
                        wolves.Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next));
                }
            }

            return msg;
        }

        public override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            if (game.SilverSpread)
                return; // No werewolf actions when silver was spread by the blacksmith

            playerList = playerList.Where(o => o != currentPlayer && !o.IsDead).ToList();
            var others = playerList.GetPlayersForRoles(RoleHelper.WolfRoles, exceptPlayer: currentPlayer).Where(x => !x.Drunk).ToList();
            var targets = playerList.Where(x => !RoleHelper.WolfRoles.Contains(x.PlayerRole) && x.PlayerRole != IRole.SnowWolf).ToList();

            var msg = game.GetLocaleString("AskEat");

            if (others.Any())
            {
                var andStr = $" {game.GetLocaleString("And").Trim()} ";
                msg += game.GetLocaleString("DiscussWith", others.Select(x => x.GetName()).Aggregate((current, a) => current + andStr + a));
            }

            var action = new EatActionRequest()
            {
                Options = targets.Select(o => new Option(o.User.PlatformId.ToString(), o.User.Name)).ToList()
            };

            action.Options.Add(new Option(null, game.GetLocaleString("Skip")));

            var message = await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(msg)
            {
                Actions = [action]
            });

            currentPlayer.CurrentQuestion = new QuestionAsked(message, action);
        }

        public override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            // Wolves act a group. Get all wolves and set their action to complete to make sure their action
            // only gets executed once

            var wolves = players.Where(o => RoleHelper.WolfRoles.Contains(o.PlayerRole)).ToList();

            foreach (var p in wolves)
            {
                p.ActionCompleted = true;
            }

            // Reset Wolf cub killed status
            game.WolfCubKilled = false;

            // Filter lists
            var aliveWolves = wolves.Where(o => !o.IsDead).ToList(); // Used to send messages about who got eaten
            var votingWolves = aliveWolves.Where(o => !o.Drunk && (o.Choice > 0 || o.Choice2 > 0)).ToList();

            nightData.WolfChoices = new List<Int64>();

            if (votingWolves.Count != 0)
            {
                var firstChoice = votingWolves
                    .Where(v => v.Choice > 0)
                    .GroupBy(v => v.Choice)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefault();

                if (firstChoice != 0)
                    nightData.WolfChoices.Add(firstChoice);

                // Second vote in case wolf cub died
                var secondChoice = votingWolves
                    .Where(v => v.Choice2 > 0 && v.Choice2 != firstChoice)
                    .GroupBy(v => v.Choice2)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefault();

                if (secondChoice != 0)
                    nightData.WolfChoices.Add(secondChoice);

                int eatCount = 0;

                foreach (var choice in nightData.WolfChoices) // should only contain values > 0
                {
                    // Refresh the aliveWolves list because one might have died by a bad visit during the first dinner
                    aliveWolves = aliveWolves.Where(o => !o.IsDead).ToList();

                    if (!aliveWolves.Any())
                        break; //if wolf dies from first choice, and was alone...

                    var target = players.FirstOrDefault(x => x.PlatformId == choice);

                    IPlayer visitorWuff;

                    try
                    {
                        visitorWuff = aliveWolves.ElementAt(Random.Shared.Next(aliveWolves.Count));
                    }
                    catch
                    {
                        visitorWuff = aliveWolves.FirstOrDefault();
                    }

                    switch (await game.VisitPlayer(visitorWuff, target))
                    {
                        case VisitResult.Success:
                            if (nightData.GuardianAngel?.Choice == target.PlatformId)
                            {
                                foreach (var wolf in aliveWolves)
                                {
                                    await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(game.GetLocaleString("GuardBlockedWolf", target.GetName())));
                                }

                                target.WasSavedLastNight = true;
                            }
                            else
                            {
                                var bitten = aliveWolves.Any(x => x.PlayerRole == IRole.AlphaWolf) && Random.Shared.Next(100) < Settings.AlphaWolfConversionChance;

                                var alpha = "";

                                if (bitten)
                                    alpha = aliveWolves.FirstOrDefault(x => x.PlayerRole == IRole.AlphaWolf).GetName();

                                //check if they are the harlot, and were home
                                switch (target.PlayerRole)
                                {
                                    case IRole.Harlot:
                                        foreach (var w in aliveWolves)
                                        {
                                            await game.AddAchievement(w, AchievementsReworked.DontStayHome);
                                        }

                                        goto default;
                                    case IRole.Cursed:
                                        await game.Transform(target, IRole.Wolf, TransformationMethod.BiteCursed, newTeamMembers: aliveWolves);
                                        break;
                                    case IRole.Drunk:
                                        if (bitten)
                                        {
                                            await game.AddAchievement(aliveWolves.First(x => x.PlayerRole == IRole.AlphaWolf), AchievementsReworked.LuckyDay);
                                            await game.BitePlayer(target, alpha);
                                        }
                                        else
                                        {
                                            await game.KillPlayer(target, Enumerations.KillMethod.Eat, killers: aliveWolves, killedByRole: IRole.Wolf);
                                            await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("WolvesEatYou")) { ImageUrl = game.GetRandomImage(game.VillagerDieImages), ShowPreview = false });

                                            foreach (var w in aliveWolves)
                                            {
                                                if (nightData.WolfChoices.Count >= 2)
                                                {
                                                    var secondvictim = players.FirstOrDefault(x => x.PlatformId == nightData.WolfChoices[1]);
                                                    var message = target != (secondvictim ?? target) ? //if the drunk is the first victim out of two, they block the second one. let's tell wolves
                                                        game.GetLocaleString("WolvesEatDrunkBlockSecondKill", target.GetName(), secondvictim.GetName()) :
                                                        game.GetLocaleString("WolvesEatDrunk", target.GetName());

                                                    await w.Platform.SendMessageToUser(w.User, new GameMessage(message));
                                                }

                                                w.Drunk = true;
                                            }
                                        }
                                        break;
                                    case IRole.Hunter:
                                        //hunter has a chance to kill....

                                        //figure out what chance they have...
                                        var chance = Settings.HunterKillWolfChanceBase + ((aliveWolves.Count() - 1) * 20);

                                        if (Random.Shared.Next(100) < chance)
                                        {
                                            //wolf dies!
                                            IPlayer shotWuff;

                                            try
                                            {
                                                shotWuff = aliveWolves.ElementAt(Random.Shared.Next(aliveWolves.Count()));
                                            }
                                            catch
                                            {
                                                shotWuff = aliveWolves.FirstOrDefault();
                                            }

                                            if (shotWuff != null)
                                            {
                                                target.HasShotHunterAttacker++;

                                                if (target.HasShotHunterAttacker == 2)
                                                    await game.AddAchievement(target, AchievementsReworked.HelpfulParanoia);

                                                if (target.HasShotHunterAttackerThisNight)
                                                    await game.AddAchievement(target, AchievementsReworked.STierHunter);

                                                target.HasShotHunterAttackerThisNight = true;

                                                if (aliveWolves.Count() > 1)
                                                {
                                                    await target.User.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("WolvesEatYou")) { ImageUrl = game.GetRandomImage(game.VillagerDieImages), ShowPreview = false });
                                                    await game.KillPlayer(target, Enumerations.KillMethod.Eat, killers: aliveWolves, killedByRole: IRole.Wolf, hunterFinalShot: false);
                                                }

                                                await game.KillPlayer(shotWuff, Enumerations.KillMethod.HunterShot, killer: target, diedByVisitingKiller: true);
                                            }
                                        }
                                        else
                                        {
                                            goto default;
                                        }
                                        break;
                                    case IRole.SerialKiller:
                                        if (bitten)
                                        {
                                            await game.BitePlayer(target, alpha);
                                            aliveWolves.First(x => x.PlayerRole == IRole.AlphaWolf).StrongestAlpha = true;
                                        }
                                        else
                                        {
                                            goto default;
                                        }
                                        break;
                                    case IRole.WiseElder:
                                        if (bitten)
                                            await game.BitePlayer(target, alpha);
                                        else
                                        {
                                            // If WiseElder was eaten once already
                                            if (target.HasUsedAbility)
                                            {
                                                goto default;
                                            }
                                            else
                                            {
                                                target.HasUsedAbility = true;

                                                foreach (var wolf in aliveWolves)
                                                {
                                                    await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(game.GetLocaleString("WolvesTriedToEatWiseElder", target.GetName())));
                                                }

                                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("WolvesAteWiseElderPM")));
                                            }
                                        }
                                        break;
                                    case IRole.Traitor:
                                        if (bitten)
                                        {
                                            await game.BitePlayer(target, alpha);
                                        }
                                        else
                                        {
                                            if (players.Count(x => !x.IsDead && (RoleHelper.WolfRoles.Contains(x.PlayerRole) || x.PlayerRole == IRole.SnowWolf)) == 1) // just looking for voteWolves is not enough because of drunk wolves
                                                await game.AddAchievement(aliveWolves.First(), AchievementsReworked.ConditionRed);

                                            goto default;
                                        }
                                        break;
                                    default:
                                        if (bitten)
                                        {
                                            await game.BitePlayer(target, alpha);
                                        }
                                        else
                                        {
                                            await game.KillPlayer(target, Enumerations.KillMethod.Eat, killers: aliveWolves, killedByRole: IRole.Wolf, hunterFinalShot: false);

                                            if (target.PlayerRole == IRole.Sorcerer)
                                            {
                                                foreach (var w in aliveWolves)
                                                    await game.AddAchievement(w, AchievementsReworked.NoSorcery);
                                            }

                                            await target.User.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("WolvesEatYou")) { ImageUrl = game.GetRandomImage(game.VillagerDieImages), ShowPreview = false });
                                        }

                                        break;
                                }
                            }

                            eatCount++;
                            break;
                        case VisitResult.Fail:
                            //no success, why?
                            switch (target.PlayerRole)
                            {
                                case IRole.Harlot:
                                    foreach (var wolf in aliveWolves)
                                    {
                                        await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(game.GetLocaleString("HarlotNotHome", target.GetName())));
                                    }
                                    break;
                                case IRole.GraveDigger:
                                    foreach (var wolf in aliveWolves)
                                    {
                                        await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(game.GetLocaleString("GraveDiggerNotHome", target.GetName())));
                                    }
                                    break;
                            }
                            break;
                        case VisitResult.VisitorDied:
                            // The poor visiting wolf died...
                            if (target.Burning)
                            {
                                foreach (var wolf in aliveWolves)
                                {
                                    await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(game.GetLocaleString("WolvesVisitBurn", target.GetName(), visitorWuff.GetName())));
                                }
                            }
                            else
                            {
                                switch (target.PlayerRole)
                                {
                                    case IRole.SerialKiller:
                                        // no need to notify
                                        break;
                                    case IRole.GraveDigger:
                                        foreach (var wolf in aliveWolves)
                                        {
                                            await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(game.GetLocaleString("WolfFellWolves", target.GetName(), visitorWuff.GetName())));
                                        }
                                        break;
                                }
                            }
                            break;
                    }

                    var gd = players.FirstOrDefault(x => x.PlayerRole == IRole.GraveDigger && !x.IsDead && x.DugGravesLastNight > 0);

                    if (gd != null)
                    {
                        //give wolves a chance to spot and kill grave digger
                        var spotChance = (20 + (30 - (30 * Math.Pow(0.5, gd.DugGravesLastNight - 1)))) / 2;

                        if (Random.Shared.Next(100) < spotChance)
                        {
                            await game.KillPlayer(gd, Enumerations.KillMethod.Spotted, killers: aliveWolves, diedByVisitingKiller: true, killedByRole: IRole.Wolf);

                            foreach (var w in aliveWolves)
                            {
                                await w.Platform.SendMessageToUser(w.User, new GameMessage(game.GetLocaleString("WolvesSpotted", gd.GetName())));
                            }

                            await gd.Platform.SendMessageToUser(gd.User, new GameMessage(game.GetLocaleString("WolvesSpottedYou")) { ImageUrl = game.GetRandomImage(game.VillagerDieImages), ShowPreview = false });
                        }
                    }
                }

                if (eatCount == 2)
                {
                    var cub = players.GetPlayersForRoles(new[] { IRole.WolfCub }, false).OrderByDescending(x => x.TimeDied).FirstOrDefault(x => x.IsDead);

                    if (cub != null)
                        await game.AddAchievement(cub, AchievementsReworked.IHelped);

                    if (players.Count(x => nightData.WolfChoices.Contains(x.PlatformId) && x.Bitten) == 2)
                        await game.AddAchievement(aliveWolves.FirstOrDefault(x => x.PlayerRole == IRole.AlphaWolf), AchievementsReworked.IncreaseThePack);
                }

                eatCount = 0;
            }
        }
    }
}