using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Werewolf.Commands.Actions.GameActions.NightActions;
using Werewolf.Database;
using Werewolf.Enumerations;
using Werewolf.Helpers;
using Werewolf.Interfaces;

using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;
using Werewolf.Node.Helpers;
using Werewolf.Models.Roles.Thieves;

namespace Werewolf.Node.Models.Roles.Thieves
{
    internal class ThiefGameRole : GameRole<Thief>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Thief;

        override public System.String GetRoleInfo(Game game)
        {
            if (game.ThiefFull)
                return LanguageHelper.GetLocaleString("RoleInfoThiefFull", game.Language, game.FallbackLanguage);
            else
                return LanguageHelper.GetLocaleString("RoleInfoThief", game.Language, game.FallbackLanguage);
        }

        public override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            if (game.GameDay != 1 && !game.ThiefFull)
                return; // Thief can only steal a role at the beginning of the game

            await this.SendBasicQuestion<ThiefActionRequest>(game, currentPlayer, playerList, "AskThief", game.ThiefFull);
        }

        public override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead)
                return;

            if (!game.ThiefFull && game.GameDay != 1)
                return;

            // Perform role changes before stealing a role
            await game.CheckRoleChanges();

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            if (!game.ThiefFull)
            {
                // If not in full thief mode, try to force a selection

                int tries = 0;

                while (target == null && tries < 10)
                {
                    tries++;

                    try
                    {
                        var choiceid = await game.ChooseRandomPlayerId(currentPlayer, false);
                        target = players.FirstOrDefault(x => x.PlatformId == choiceid);
                    }
                    catch (Exception e)
                    {
                        await game.LogAllExceptions(e);
                    }
                }

                if (tries > 0)
                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ThiefStealChosen", target.GetName())));

                switch (await game.VisitPlayer(currentPlayer, target))
                {
                    case VisitResult.Success:
                        await this.StealRole(game, currentPlayer, target, players);
                        break;
                    case VisitResult.VisitorDied:
                        // don't steal from SKs :P
                        break;
                }
            }
            else if (currentPlayer.Frozen)
            {
                return; // Do not steal when frozen when playing with full thief mode
            }
            else
            {
                switch (await game.VisitPlayer(currentPlayer, target))
                {
                    case VisitResult.Success:
                        if (Random.Shared.Next(100) < Settings.ThiefStealChance && !RoleHelper.WolfRoles.Contains(target.PlayerRole) && target.PlayerRole != IRole.Cultist && target.PlayerRole != IRole.SnowWolf)
                            await this.StealRole(game, currentPlayer, target, players);
                        else goto fail;
                        break;
                    case VisitResult.VisitorDied:
                        if (!target.Burning && target.PlayerRole == IRole.GraveDigger)
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ThiefFell", target.GetName())));
                        else if (target.PlayerRole == IRole.SerialKiller)
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("StealKiller")));

                        break;
                    case VisitResult.Fail:
                    fail:
                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ThiefStealFailed", target.GetName())));
                        break;
                    case VisitResult.AlreadyDead:
                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ThiefStealDead", target.GetName())));
                        break;
                }
            }
        }

        private async Task StealRole(Game game, IPlayer thief, IPlayer target, IEnumerable<IPlayer> players)
        {
            if (target.IsDead) // ThiefFull must be false at this point, because of the VisitPlayer method
            {
                await thief.Platform.SendMessageToUser(thief.User, new GameMessage(game.GetLocaleString("ThiefStealDead", target.GetName())));

                try
                {
                    int tries = 0;

                    do
                    {
                        tries++;
                        try
                        {
                            var choiceid = await game.ChooseRandomPlayerId(thief, false);
                            target = players.FirstOrDefault(x => x.PlatformId == choiceid);
                        }
                        catch (Exception e)
                        {
                            await game.LogAllExceptions(e);
                        }
                    } while (target == null && tries < 10);

                    thief.Choice = target.PlatformId;
                    await thief.Platform.SendMessageToUser(thief.User, new GameMessage(game.GetLocaleString("ThiefStealChosen", target.GetName())));
                }
                catch (Exception e)
                {
                    await game.LogAllExceptions(e);
                    // just to make sure a target is chosen?
                    target = players.FirstOrDefault(x => !x.IsDead && x != thief);
                }
            }

            if (await game.VisitPlayer(thief, target) != VisitResult.Success) return;

            //swap roles
            var targetRole = target.PlayerRole;
            var targetRoleModel = target.RoleModel;
            var targetBullet = target.Bullet;
            var targetHasUsedAbility = target.HasUsedAbility;

            // the target first
            await game.Transform(target, game.ThiefFull ? IRole.Thief : IRole.Villager, TransformationMethod.ThiefStolen);

            // then the thief
            await game.Transform(thief, targetRole, TransformationMethod.ThiefSteal, newRoleModel: targetRoleModel, bullet: targetBullet, hasUsedAbility: targetHasUsedAbility, roleModel: target);
        }
    }
}
