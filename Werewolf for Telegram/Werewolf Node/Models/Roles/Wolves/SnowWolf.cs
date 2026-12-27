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
using Werewolf.Models.Roles.Wolves;

namespace Werewolf.Node.Models.Roles.Wolves
{
    internal class SnowWolfGameRole : GameRole<SnowWolf>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => Roles.NightActionOrder.SnowWolf;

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
                return;

            var targets = playerList.Where(o => !RoleHelper.WolfRoles.Contains(o.PlayerRole) && !o.Frozen).ToList(); // don't freeze one player twice in a row

            await this.SendBasicQuestion<SnowWolfFreezeActionRequest>(game, currentPlayer, targets, "AskFreeze");
        }

        public override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Choice <= 0)
                return;

            var target = players.FirstOrDefault(x => !x.IsDead && x.PlatformId == currentPlayer.Choice);

            if (target == null)
                return;

            switch (await game.VisitPlayer(currentPlayer, target))
            {
                case VisitResult.Success:
                    if (target.PlayerRole == IRole.SerialKiller)
                    {
                        target.Frozen = true;

                        await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("SKFrozen")));
                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SuccessfulFreeze", target.GetName())));
                    }
                    else if (nightData.GuardianAngel != null && nightData.GuardianAngel.Choice == target.PlatformId) // GA protects from being frozen
                    {
                        target.WasSavedLastNight = true;

                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("GuardBlockedSnowWolf", target.GetName())));
                    }
                    else if (target.PlayerRole == IRole.Hunter)
                    {
                        if (Random.Shared.Next(100) < 50)
                        {
                            target.Frozen = true;

                            await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("DefaultFrozen")));
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SuccessfulFreeze", target.GetName())));
                        }
                        else
                        {
                            await game.KillPlayer(currentPlayer, Enumerations.KillMethod.HunterShot, killer: target, diedByVisitingKiller: true);
                        }
                    }
                    else // go and freeze that player!
                    {
                        target.Frozen = true;

                        switch (target.PlayerRole)
                        {
                            case IRole.Harlot:
                                currentPlayer.FrozeHarlot = true;

                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("HarlotFrozen")));
                                break;
                            case IRole.Chemist:
                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("ChemistFrozen")));
                                break;
                            case IRole.Cultist:
                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("CultistFrozen")));
                                break;
                            case IRole.CultistHunter:
                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("CHFrozen")));
                                break;
                            case IRole.Fool:
                            case IRole.Seer:
                            case IRole.Sorcerer:
                            case IRole.Oracle:
                            case IRole.Augur:
                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("SeeingFrozen")));
                                break;
                            case IRole.GuardianAngel:
                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("GAFrozen")));
                                nightData.GuardianAngel = null; // Reset the guardian angel so it no longer protects people
                                break;
                            case IRole.Thief:
                                if (game.ThiefFull)
                                    await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("ThiefFrozen")));
                                else
                                    await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("DefaultFrozen")));
                                break;
                            case IRole.GraveDigger:
                                if (target.DugGravesLastNight < 1)
                                    await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("DefaultFrozen")));
                                else
                                {
                                    game.LastGrave = game.SecondLastGrave; // tonight's graves have never been dug

                                    await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("GraveDiggerFrozen")));
                                    target.DugGravesLastNight = 0;
                                }
                                break;
                            case IRole.Chef:
                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("ChefFrozen")));
                                break;
                            case IRole.Barkeep:
                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("BarkeepFrozen")));
                                break;
                            case IRole.Arsonist:
                                // Arsonist can act despite being frozen.
                                // target.Frozen is still true, so the snow wolf cannot freeze them a second time in a row.
                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("ArsonistNotFrozen")));
                                break;
                            default:
                                await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("DefaultFrozen")));
                                break;
                        }

                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SuccessfulFreeze", target.GetName())));
                    }
                    break;
            }
        }
    }
}
