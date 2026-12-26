using Werewolf.Database;
using Werewolf.Commands.Actions.GameActions.DayActions;
using Werewolf.Enumerations;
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
    internal class Pumkin : PlayerRole
    {
        internal override IRole RoleValue => IRole.Spumpkin;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => Roles.DayActionOrder.Pumpkin;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            await this.SendBasicQuestion<PumpkinActionRequest>(game, currentPlayer, players, "AskDetonate");
        }

        internal override async Task PerformDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (currentPlayer.IsDead || currentPlayer.Choice <= 0)
                return;

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            if (target != null)
            {
                if (Random.Shared.Next(100) < 40)
                {
                    //update database
                    switch (target.PlayerRole)
                    {
                        case IRole.WiseElder:
                            game.SendWithQueue(game.GetLocaleString("Detonation", currentPlayer.GetName(), target.GetName(), !game.DbGroup.HasFlag(GroupConfig.ShowRolesDeath) 
                                ? "" 
                                : $"{target.GetName()} {game.GetLocaleString("Was")} {game.GetDescription(target.PlayerRole)}"));
                            game.SendWithQueue(game.GetLocaleString("DetonatedWiseElder", currentPlayer.GetName(), target.GetName()));
                            await game.Transform(currentPlayer, IRole.Villager, TransformationMethod.KillElder);
                            break;
                        default:
                            game.SendWithQueue(game.GetLocaleString("Detonation", currentPlayer.GetName(), target.GetName(), !game.DbGroup.HasFlag(GroupConfig.ShowRolesDeath) 
                                ? "" 
                                : $"{target.GetName()} {game.GetLocaleString("Was")} {game.GetDescription(target.PlayerRole)}"));
                            break;
                    }

                    await game.KillPlayer(currentPlayer, killMethod: null, killer: null, isNight: false);
                    await game.KillPlayer(target, Enumerations.KillMethod.Shoot, killer: currentPlayer, isNight: false);
                }
                else
                {
                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("SpumpkinFailDetonate", target.GetName())));
                }
            }
        }
    }
}
