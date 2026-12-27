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
using Werewolf.Models.Roles;

namespace Werewolf.Node.Models.Roles
{
    internal class CultistGameRole : GameRole<Cultist>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Cult;

        public override String GetRoleInfo(Game game)
        {
            var msg = base.GetRoleInfo(game);

            if (game.Players?.Count(x => x.PlayerRole == IRole.Cultist && !x.IsDead) > 1)
            {
                msg += " " + LanguageHelper.GetLocaleString("CultistsList", game.Language, game.FallbackLanguage,
                    game.Players?.Where(x => x.PlayerRole == IRole.Cultist && !x.IsDead).Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next));
            }

            return msg;
        }

        public override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            playerList = playerList.Where(o => o != currentPlayer && !o.IsDead).ToList();
            var others = playerList.Where(o => o.PlayerRole == IRole.Cultist).ToList();
            var targets = playerList.Where(o => o.PlayerRole != IRole.Cultist).ToList();

            var msg = game.GetLocaleString("AskConvert");

            if (others.Any())
            {
                var andStr = $" {game.GetLocaleString("And").Trim()} ";
                msg += game.GetLocaleString("DiscussWith", others.Select(x => x.GetName()).Aggregate((current, a) => current + andStr + a));
            }

            var action = new CultistConvertActionRequest()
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
            var roleGroup = players.Where(x => x.PlayerRole == IRole.Cultist && !x.IsDead).ToList();
            var voteGroup = roleGroup.Where(x => !x.Frozen).ToList();

            if (voteGroup.Any())
            {
                var votechoice = voteGroup.Where(x => x.Choice != 0 && x.Choice != -1);

                long choice = 0;

                if (votechoice.Any())
                    choice = votechoice.GroupBy(x => x.Choice).OrderByDescending(x => x.Count()).First().Key;

                if (choice != 0 && choice != -1)
                {
                    var target = players.FirstOrDefault(x => x.PlatformId == choice);
                    var newbie = voteGroup.OrderByDescending(x => x.DayCult).First();

                    switch (await game.VisitPlayer(newbie, target))
                    {
                        case VisitResult.Success:
                            //check if they are the hunter
                            switch (target.PlayerRole)
                            {
                                case IRole.Hunter:
                                    //first, check if they got converted....
                                    if (Random.Shared.Next(100) < Settings.HunterConversionChance)
                                    {
                                        await this.ConvertToCult(game, players, target, voteGroup);
                                    }
                                    else
                                    {
                                        if (Random.Shared.Next(100) < Settings.HunterKillCultChance)
                                        {
                                            target.HasShotHunterAttacker++;

                                            if (target.HasShotHunterAttacker == 2)
                                                await game.AddAchievement(target, AchievementsReworked.HelpfulParanoia);

                                            if (target.HasShotHunterAttackerThisNight)
                                                await game.AddAchievement(target, AchievementsReworked.STierHunter);

                                            target.HasShotHunterAttackerThisNight = true;

                                            await game.KillPlayer(newbie, Enumerations.KillMethod.HunterCult, killer: target, diedByVisitingKiller: true);

                                            //notify everyone
                                            foreach (var c in voteGroup)
                                            {
                                                await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultConvertHunter", newbie.GetName(), target.GetName())));
                                            }
                                        }
                                        else
                                        {
                                            foreach (var c in voteGroup)
                                            {
                                                await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultUnableToConvert", newbie.GetName(), target.GetName())));
                                            }

                                            await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("CultAttempt")));
                                        }
                                    }
                                    break;
                                case IRole.CultistHunter:
                                    //kill the newest cult member
                                    await game.KillPlayer(newbie, Enumerations.KillMethod.Hunt, killer: target, diedByVisitingKiller: true);
                                    await game.AddAchievement(newbie, AchievementsReworked.CultFodder);

                                    //notify everyone
                                    foreach (var c in voteGroup)
                                    {
                                        await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultConvertCultHunter", newbie.GetName(), target.GetName())));
                                    }

                                    await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("CultHunterKilledCultVisit", newbie.GetName(), game.CountCultistsAlive())));
                                    break;
                                case IRole.Wolf:
                                case IRole.AlphaWolf:
                                case IRole.WolfCub:
                                case IRole.Lycan:
                                    var wolves = players.GetPlayersForRoles(RoleHelper.WolfRoles).ToList();
                                    var voteWolves = wolves.Where(x => !x.Drunk).ToList();

                                    if (voteWolves.Any(x => (x.Choice != 0 && x.Choice != -1) || (x.Choice2 != 0 && x.Choice2 != -1))) //did wolves go eating?
                                    {
                                        foreach (var c in voteGroup)
                                        {
                                            await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName())));
                                        }
                                    }
                                    else //stayed home!
                                    {
                                        //kill the newest cult member
                                        await game.KillPlayer(newbie, Enumerations.KillMethod.VisitWolf, killer: target, diedByVisitingKiller: true, killedByRole: IRole.Wolf);

                                        foreach (var c in voteGroup)
                                        {
                                            await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultConvertWolf", newbie.GetName(), target.GetName())));
                                        }

                                        await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("CultAttempt"))); //only notify if they were home
                                    }
                                    break;
                                case IRole.SnowWolf:
                                    if (target.Choice != -1 && target.Choice != 0) // did snow wolf go freezing?
                                    {
                                        foreach (var c in voteGroup)
                                        {
                                            // Send(this.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName()), c.Id);
                                            await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName())));
                                        }
                                    }
                                    else // stayed home!
                                    {
                                        await game.KillPlayer(newbie, Enumerations.KillMethod.VisitWolf, killer: target, diedByVisitingKiller: true, killedByRole: IRole.Wolf);

                                        foreach (var c in voteGroup)
                                        {
                                            await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultConvertWolf", newbie.GetName(), target.GetName())));
                                        }

                                        await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("CultAttempt"))); //only notify if they were home
                                    }
                                    break;
                                case IRole.GuardianAngel:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.GuardianAngelConversionChance);
                                    break;
                                case IRole.Harlot:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.HarlotConversionChance);
                                    break;
                                case IRole.Arsonist:
                                    if (target.Choice == -1 || target.Frozen)
                                    {
                                        await this.ConvertToCult(game, players, target, voteGroup, 0);
                                    }
                                    else
                                    {
                                        foreach (var c in voteGroup)
                                        {
                                            await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName())));
                                        }
                                    }
                                    break;
                                case IRole.Seer:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.SeerConversionChance);
                                    break;
                                case IRole.Sorcerer:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.SorcererConversionChance);
                                    break;
                                case IRole.Blacksmith:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.BlacksmithConversionChance);
                                    break;
                                case IRole.Detective:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.DetectiveConversionChance);
                                    break;
                                case IRole.Cursed:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.CursedConversionChance);
                                    break;
                                case IRole.Doppelgänger:
                                case IRole.Thief:
                                case IRole.Spumpkin:
                                    await this.ConvertToCult(game, players, target, voteGroup, 0);
                                    break;
                                case IRole.Oracle:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.OracleConversionChance);
                                    break;
                                case IRole.Sandman:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.SandmanConversionChance);
                                    break;
                                case IRole.WiseElder:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.WiseElderConversionChance);
                                    break;
                                case IRole.Pacifist:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.PacifistConversionChance);
                                    break;
                                case IRole.GraveDigger:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.GraveDiggerConversionChance);
                                    break;
                                case IRole.Augur:
                                    await this.ConvertToCult(game, players, target, voteGroup, Settings.AugurConversionChance);
                                    break;
                                default:
                                    await this.ConvertToCult(game, players, target, voteGroup);
                                    break;
                            }
                            break;
                        case VisitResult.AlreadyDead:
                            if (!target.Burning)
                            {
                                foreach (var c in voteGroup)
                                {
                                    await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultTargetDead", target.GetName())));
                                }
                            }
                            break;
                        case VisitResult.VisitorDied:
                            switch (target.PlayerRole)
                            {
                                case IRole.SerialKiller:
                                    foreach (var c in voteGroup)
                                    {
                                        await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultConvertSerialKiller", newbie.GetName(), target.GetName())));
                                    }
                                    break;
                                case IRole.GraveDigger:
                                    foreach (var c in voteGroup)
                                    {
                                        await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultConvertGraveDigger", newbie.GetName(), target.GetName())));
                                    }

                                    break;
                            }
                            break;
                        case VisitResult.Fail:
                            foreach (var c in voteGroup)
                            {
                                await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName())));
                            }

                            break;
                    }
                }
            }

            foreach (var p in roleGroup)
            {
                p.ActionCompleted = true;
            }
        }

        private async Task ConvertToCult(Game game, IEnumerable<IPlayer> players, IPlayer target, IEnumerable<IPlayer> voteCult, Int32 chance = 100)
        {
            var cultists = players.GetPlayersForRoles(new[] { IRole.Cultist });

            if (Random.Shared.Next(100) < chance)
            {
                if (target.PlayerRole == IRole.Harlot)
                {
                    foreach (var c in voteCult)
                    {
                        await game.AddAchievement(c, AchievementsReworked.DontStayHome);
                    }
                }

                await game.Transform(target, IRole.Cultist, TransformationMethod.ConvertToCult, newTeamMembers: cultists, oldTeamMates: players.Where(x => x.PlayerRole == IRole.Mason && x.PlatformId != target.PlatformId && !x.IsDead));
            }
            else
            {
                foreach (var c in cultists)
                {
                    await c.Platform.SendMessageToUser(c.User, new GameMessage(game.GetLocaleString("CultUnableToConvert", voteCult.OrderByDescending(x => x.DayCult).First().GetName(), target.GetName())));
                }

                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("CultAttempt")));
            }
        }
    }
}
