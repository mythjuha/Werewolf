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

namespace Werewolf.Node.Models.Roles
{
    internal class Arsonist : PlayerRole
    {
        internal override IRole RoleValue => IRole.Arsonist;
        internal override Team Team { get; set; } = Team.Arsonist;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Arsonist;

        internal override async Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            players = players.Where(o => o != currentPlayer && !o.IsDead).ToList();
            var targets = players.Where(o => !o.Doused).ToList();
            var alreadyDoused = players.Where(o => o.Doused).ToList();

            var action = new ArsonistActionRequest()
            {
                Options = targets.Select(o => new Option(o.User.PlatformId.ToString(), o.User.Name)).ToList()
            };

            String msg;

            if (alreadyDoused.Any())
            {
                action.Options.Add(new Option("Spark", game.GetLocaleString("Spark")));

                var andStr = game.GetLocaleString("And");
                msg = game.GetLocaleString("AskArsonist") + "\n";
                msg += game.GetLocaleString("AlreadyDousedList", alreadyDoused.Select(x => x.GetName()).Aggregate((current, a) => current + andStr + a));
            }
            else
            {
                msg = game.GetLocaleString("AskArsonistNoDoused");
            }

            action.Options.Add(new Option(null, game.GetLocaleString("Skip")));

            var message = await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(msg)
            {
                Actions = [action]
            });

            currentPlayer.CurrentQuestion = new QuestionAsked(message, action);
        }

        internal override async Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            if (currentPlayer.IsDead || currentPlayer.Choice == 0 || currentPlayer.Choice == -1)
                return;

            if (currentPlayer.Choice == -2) //Spark
            {
                var burning = players.Where(x => !x.IsDead && x.Doused && x.PlayerRole != IRole.Arsonist).ToList();

                foreach (var burn in burning)
                {
                    if (nightData.GuardianAngel?.Choice == burn.PlatformId)
                        burn.WasSavedLastNight = true;
                    else
                    {
                        await game.KillPlayer(burn, Enumerations.KillMethod.Burn, killer: currentPlayer, hunterFinalShot: false,
                            dyingSimultaneously: burning.Where(x => (nightData.GuardianAngel?.Choice ?? 0) != x.PlatformId).ToList());

                        burn.Doused = false;
                        burn.Burning = true;

                        await burn.Platform.SendMessageToUser(burn.User, new GameMessage(game.GetLocaleString("Burn")) { ImageUrl = game.GetRandomImage(game.BurnToDeath), ShowPreview = false });
                    }
                }

                if (players.Count(x => x.Burning) >= 5)
                {
                    await game.AddAchievement(currentPlayer, AchievementsReworked.PlayingWithTheFire);

                    if (players.Count(x => x.Burning) >= 10)
                        await game.AddAchievement(currentPlayer, AchievementsReworked.Firework);
                }
            }
            else
            {
                var doused = players.FirstOrDefault(x => x.PlatformId == currentPlayer.Choice);

                if (doused == null)
                    return;

                if (await game.VisitPlayer(currentPlayer, doused) == VisitResult.Success)
                {
                    doused.Doused = true;
                    // Send(this.GetLocaleString("Doused", doused.GetName()), arsonist.Id);
                    await currentPlayer.Platform.SendMessageToUser(currentPlayer.User, new GameMessage(game.GetLocaleString("Doused", doused.GetName())));
                }
            }
        }
    }
}
