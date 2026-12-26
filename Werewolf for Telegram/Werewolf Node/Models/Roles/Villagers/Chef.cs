using Werewolf.Database;
using Werewolf.Commands.Actions.GameActions.DayActions;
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
    internal class Chef : PlayerRole
    {
        internal override IRole RoleValue => IRole.Chef;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => Roles.DayActionOrder.Chef;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Chef;

        internal override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            // we determine the current chef here, so even if thief steals, this chef Finalization action takes place correctly

            if (currentPlayer.IsDead)
                return;

            nightData.ChefTarget = players.FirstOrDefault(x => x.IsActionTracked && (!x.IsDead || x.DiedLastNight));

            // Special cases: a grave digger digging graves, an arsonist sparking, and a wolf in a pack trying to eat someone
            // do not *visit* anyone, but still leave their house!
            nightData.ChefTargetLeftHouse = nightData.ChefTarget != null &&
                                  ((nightData.ChefTarget.PlayerRole == IRole.GraveDigger && nightData.ChefTarget.DugGravesLastNight > 0) 
                                  || (nightData.ChefTarget.PlayerRole == IRole.Arsonist && nightData.ChefTarget.Choice == -2)
                                  || (players.Where(o => !o.IsDead && RoleHelper.WolfRoles.Contains(o.PlayerRole)).Contains(nightData.ChefTarget) && nightData.WolfChoices.Any(x => x != 0 && x != 1)));
        }

        internal override async Task NightFinalization(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.Frozen)
                return;

            // send action tracking result to chef regardless of whether the target is already dead by now or not.

            if (nightData.ChefTarget == null)
                return;

            Boolean leftHouse = nightData.ChefTargetLeftHouse || nightData.ChefTarget.VisitingSameNightCount > 0;
            Int32 visitors = nightData.ChefTarget.BeingVisitedSameNightCount;

            String actionTracked;

            if (leftHouse)
            {
                if (visitors > 1)
                    actionTracked = game.GetLocaleString("ActionTrackNotHomeVisitedByMul", nightData.ChefTarget.GetName(), visitors);
                else if (visitors == 1)
                    actionTracked = game.GetLocaleString("ActionTrackNotHomeVisitedByOne", nightData.ChefTarget.GetName());
                else
                    actionTracked = game.GetLocaleString("ActionTrackNotHomeNotVisited", nightData.ChefTarget.GetName());
            }
            else
            {
                if (visitors > 1)
                    actionTracked = game.GetLocaleString("ActionTrackHomeVisitedByMul", nightData.ChefTarget.GetName(), visitors);
                else if (visitors == 1)
                    actionTracked = game.GetLocaleString("ActionTrackHomeVisitedByOne", nightData.ChefTarget.GetName());
                else
                {
                    actionTracked = game.GetLocaleString("ActionTrackHomeNotVisited", nightData.ChefTarget.GetName());

                    currentPlayer.FoodWastedOnPlayers.Add(nightData.ChefTarget.PlatformId);

                    if (currentPlayer.FoodWastedOnPlayers.Count >= 3)
                        await game.AddAchievement(currentPlayer, AchievementsReworked.FoodWaste);
                }
            }

            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(actionTracked));

            if (visitors >= 3)
                await game.AddAchievement(currentPlayer, AchievementsReworked.TrafficControl);

            if (nightData.ChefTarget.DiedLastNight)
                await game.AddAchievement(currentPlayer, AchievementsReworked.DefinitelyDead);
        }

        internal override async Task SendDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            await this.SendBasicQuestion<ChefActionRequest>(game, currentPlayer, players, "AskChef");
        }

        internal override async Task PerformDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            if (currentPlayer.IsDead || currentPlayer.Choice <= 0)
                return;

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice && !x.IsDead);

            if (target != null)
                target.IsActionTracked = true;
        }
    }
}
