using Werewolf.Database;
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
    internal class Barkeeper : PlayerRole
    {
        internal override IRole RoleValue => IRole.Barkeep;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Barkeep;

        internal override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.Frozen)
                return;

            if (currentPlayer.IsDead && !currentPlayer.Burning)
                return; // if the bar is on flames, people do visit it (and die)

                var goToBarChance = 1000.0 / (players.Count() + 5); // in percent, i.e. 50 means the chance is 1 in 2. This is true at 15 players.
                var barGoers = players.Where(x => !x.IsDead && x.PlayerRole == IRole.Villager && Random.Shared.Next(100) < goToBarChance).ToList();

            if (barGoers.Count == 0)
            {
                // Send(this.GetLocaleString("BarOpenEmpty"), barkeep.Id);
                await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("BarOpenEmpty")));

                currentPlayer.ConsecutiveNoBarVisitors++;

                if (players.Count() >= 10 && currentPlayer.ConsecutiveNoBarVisitors >= 3)
                    await game.AddAchievement(currentPlayer, AchievementsReworked.GoingOutOfBusiness);
            }
            else
            {
                currentPlayer.ConsecutiveNoBarVisitors = 0;

                if (barGoers.Count >= 3)
                    await game.AddAchievement(currentPlayer, AchievementsReworked.LiquidBusiness);

                List<string> newDrunks = new List<string>();

                foreach (var barGoer in barGoers)
                {
                    switch (await game.VisitPlayer(barGoer, currentPlayer))
                    {
                        // should always be success, unless the arsonist set the bar on fire that night, in which case the visitors die.
                        case VisitResult.Success:
                            barGoer.BarVisits++;

                            if (barGoer.BarVisits >= Settings.BarVisitsTillDrunk)
                            {
                                await game.Transform(barGoer, IRole.Drunk, TransformationMethod.VisitBarTooOften);
                                await barGoer.Platform.SendMessageToUser(barGoer.User, new GameMessage(game.GetLocaleString("VillagerVisitBarTurns", currentPlayer.GetName())));

                                newDrunks.Add(barGoer.GetName());
                            }
                            else
                            {
                                await barGoer.Platform.SendMessageToUser(barGoer.User, new GameMessage(game.GetLocaleString("VillagerVisitBar", barGoer.BarVisits)));
                            }

                            break;
                        case VisitResult.VisitorDied:
                            if (barGoer.DiedByVisitingVictim && barGoer.KilledByRole == IRole.Arsonist)
                            {
                                await game.AddAchievement(barGoer, AchievementsReworked.GoingDownWithMyBeer);
                                await barGoer.Platform.SendMessageToUser(barGoer.User, new GameMessage(game.GetLocaleString("VillagerVisitBurningBar")) { ImageUrl = game.GetRandomImage(game.BurnToDeath), ShowPreview = false });
                            }
                            break;
                    }
                }

                var barkeepMsg = game.GetLocaleString("BarOpenFull", barGoers.Count);

                if (newDrunks.Any())
                    barkeepMsg += "\n" + game.GetLocaleString("BarNewDrunks", String.Join(", ", newDrunks));

                if (!currentPlayer.IsDead) // if barkeep died tonight, don't bother telling them what happened in their bar.
                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(barkeepMsg));
            }
        }
    }
}
