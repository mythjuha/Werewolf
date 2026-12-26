using Werewolf.Database;
using Werewolf.Commands.Actions.GameActions.DayActions;
using Werewolf.Enumerations;
using Werewolf.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Extensions;
using Werewolf.Node.Helpers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class Gunner : PlayerRole
    {
        internal override IRole RoleValue => IRole.Gunner;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => Roles.DayActionOrder.Gunner;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (currentPlayer.Bullet == 0)
                return;

            await this.SendBasicQuestion<GunnerActionRequest>(game, currentPlayer, players, "AskShoot");
        }

        internal override async Task PerformDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (currentPlayer.IsDead || currentPlayer.Choice <= 0)
                return;

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            if (target != null)
            {
                //kill them
                currentPlayer.Bullet--;
                currentPlayer.HasUsedAbility = true;

                if (new[] { IRole.Wolf, IRole.AlphaWolf, IRole.WolfCub, IRole.Cultist, IRole.SerialKiller, IRole.Lycan, IRole.SnowWolf, IRole.Arsonist }.Contains(target.PlayerRole))
                    currentPlayer.BulletHitBaddies++;

                //update database
                switch (target.PlayerRole)
                {
                    case IRole.Harlot:
                        game.SendWithQueue(game.DbGroup.HasFlag(GroupConfig.ShowRolesDeath) 
                            ? game.GetLocaleString("HarlotShot", currentPlayer.GetName(), target.GetName()) 
                            : game.GetLocaleString("DefaultShot", currentPlayer.GetName(), target.GetName(), ""));
                        break;
                    case IRole.WiseElder:
                        game.SendWithQueue(game.GetLocaleString("DefaultShot", currentPlayer.GetName(), target.GetName(), !game.DbGroup.HasFlag(GroupConfig.ShowRolesDeath) 
                            ? "" 
                            : $"{target.GetName()} {game.GetLocaleString("Was")} {game.GetDescription(target.PlayerRole)}"));

                        game.SendWithQueue(game.GetLocaleString("GunnerShotWiseElder", currentPlayer.GetName(), target.GetName()));
                        await game.Transform(currentPlayer, IRole.Villager, TransformationMethod.KillElder, bullet: 0);

                        break;
                    default:
                        game.SendWithQueue(game.GetLocaleString("DefaultShot", currentPlayer.GetName(), target.GetName(), !game.DbGroup.HasFlag(GroupConfig.ShowRolesDeath)
                            ? "" 
                            : $"{target.GetName()} {game.GetLocaleString("Was")} {game.GetDescription(target.PlayerRole)}"));
                        break;
                }

                await game.KillPlayer(target, Enumerations.KillMethod.Shoot, killer: currentPlayer, isNight: false);
            }
        }
    }
}
