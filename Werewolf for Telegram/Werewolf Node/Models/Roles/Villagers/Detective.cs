using Database;
using Shared.Commands.Actions.GameActions.DayActions;
using Shared.Commands.Actions.GameActions.NightActions;
using Shared.Enumerations;
using Shared.Helpers;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Werewolf_Node.Enumerations;
using Werewolf_Node.Extensions;
using Werewolf_Node.Helpers;
using static Shared.Commands.SelectionActionRequest;

namespace Werewolf_Node.Models.Roles.Villagers
{
    internal class Detective : PlayerRole
    {
        internal override IRole RoleValue => IRole.Detective;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => Roles.DayActionOrder.Detective;
        internal override NightActionOrder? NightActionOrder => null;

        internal override async Task SendDayAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            await this.SendBasicQuestion<DetectiveActionRequest>(game, currentPlayer, players, "AskDetect");
        }

        internal override async Task PerformDayAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (currentPlayer.IsDead || currentPlayer.Choice <= 0)
                return;

            //first off, chance to tell wolves
            if (Random.Shared.Next(100) < Settings.ChanceDetectiveCaught)
            {
                IRole[] wolves = [.. RoleHelper.WolfRoles, IRole.SnowWolf];

                foreach (var w in players.GetPlayersForRoles(wolves))
                {
                    await w.Platform.SendMessageToUser(w.User, new GameMessage(game.GetLocaleString("DetectiveCaught", currentPlayer.GetName())));
                }
            }

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            if (target != null)
            {
                await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("DetectiveSnoop", target.GetName(), game.GetDescription(target.PlayerRole))));

                IRole[] villains = [.. RoleHelper.WolfRoles, IRole.SnowWolf, IRole.Cultist, IRole.SerialKiller, IRole.Arsonist];
                
                //if snooped non-bad-roles:
                if (!villains.Contains(target.PlayerRole))
                {
                    currentPlayer.CorrectSnooped.Clear();     //clear correct snoop list
                }
                else
                {
                    if (currentPlayer.CorrectSnooped.Contains(target.PlatformId))    //check if it is a re-snoop of correct roles
                        currentPlayer.CorrectSnooped.Clear();                       //clear the correct snoop list

                    currentPlayer.CorrectSnooped.Add(target.PlatformId);             //add the current snoop to list

                    //if snooped 4 times correct continously
                    if (currentPlayer.CorrectSnooped.Count >= 4)
                    {
                        await game.AddAchievement(currentPlayer, AchievementsReworked.Streetwise);
                        currentPlayer.CorrectSnooped.Clear();
                    }
                }
            }
        }
    }
}
