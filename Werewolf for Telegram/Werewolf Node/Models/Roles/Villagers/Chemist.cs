using Database;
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

namespace Werewolf_Node.Models.Roles.Villagers
{
    internal class Chemist : PlayerRole
    {
        internal override IRole RoleValue => IRole.Chemist;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Chemist;

        internal override async Task SendNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> playerList)
        {
            if (currentPlayer.HasUsedAbility)
            {
                await this.SendBasicQuestion<ChemistActionRequest>(game, currentPlayer, playerList, "AskChemist");
            }
            else
            {
                currentPlayer.HasUsedAbility = true;
                currentPlayer.Choice = -1;
                await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ChemistBrewing")));
            }
        }

        internal override async Task PerformNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Frozen)
                return;

            var target = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

            if (target == null)
                return;

            switch (await game.VisitPlayer(currentPlayer, target))
            {
                case VisitResult.Success:
                    if (Random.Shared.Next(100) < Settings.ChemistSuccessChance) // chemist kills his target
                    {
                        currentPlayer.HasUsedAbility = false;

                        await game.KillPlayer(target, Enumerations.KillMethod.Chemistry, killer: currentPlayer);
                        await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("ChemistVisitYouSuccess")));
                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ChemistSuccess", target.GetName())));

                        if (++currentPlayer.ChemistVisitSurviveCount == 3)
                            await game.AddAchievement(currentPlayer, AchievementsReworked.GoodChoiceForYou);
                        if (target.WasSavedLastNight && nightData.GuardianAngel != null)
                            await game.AddAchievement(nightData.GuardianAngel, AchievementsReworked.AtLeastYouTried);
                    }
                    else // chemist commits suicide by accident... oops!
                    {
                        currentPlayer.HasUsedAbility = false;

                        await game.KillPlayer(currentPlayer, Enumerations.KillMethod.Chemistry, killer: currentPlayer);

                        currentPlayer.ChemistFailed = true;

                        await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("ChemistVisitYouFail", currentPlayer.GetName())));
                        await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ChemistFail", target.GetName())));
                    }
                    break;
                case VisitResult.AlreadyDead:
                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ChemistTargetDead", target.GetName())));
                    break;
                case VisitResult.Fail:
                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ChemistTargetEmpty", target.GetName())));
                    break;
                case VisitResult.VisitorDied:
                    switch (target.PlayerRole)
                    {
                        case IRole.SerialKiller:
                            await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("ChemistVisitYouSK", currentPlayer.GetName())));
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ChemistSK", target.GetName())));
                            break;
                        case IRole.GraveDigger:
                            await target.Platform.SendMessageToUser(target.User, new GameMessage(game.GetLocaleString("ChemistFellDigger", currentPlayer.GetName())));
                            await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("ChemistFell", target.GetName())));
                            break;
                    }
                    break;
            }
        }
    }
}