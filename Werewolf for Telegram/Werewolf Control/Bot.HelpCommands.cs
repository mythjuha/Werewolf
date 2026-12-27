using Microsoft.Extensions.DependencyInjection;
using NetCord;
using System.Linq;
using System.Threading.Tasks;
using Werewolf.Commands.HelpCommands;
using Werewolf.Control.Extensions;
using Werewolf.Database;
using Werewolf.Enumerations;
using Werewolf.Helpers;
using Werewolf.Interfaces;
using Werewolf.Models;

namespace Werewolf.Control
{
    internal partial class Bot : IGameCommandListener<RoleListCommand>, 
        IGameCommandListener<AboutCommand>
    {
        public async Task ProcessCommand(RoleListCommand command, IGamePlatform platform)
        {
            using var db = new WWCoreContext();

            var roleTypes = ReflectionHelper.GetTypesImplementingAbstract<PlayerRole>();
            var roles = roleTypes.Select(t => (PlayerRole)ActivatorUtilities.CreateInstance(this.ServiceProvider, t)).OrderBy(o => nameof(o)).ToList();
            var teams = roles.GroupBy(o => o.Team).OrderBy(o => o.Key).ToList();

            foreach (var team in teams)
            {
                await command.User.Platform.SendMessageToUser(command.User, new GameMessage($"Team {team.Key.ToString()}")
                {
                    Actions = team.Select(o => new AboutCommandAction(o.RoleValue.ToString(), o.RoleValue.GetRoleAttribute().Emoji)
                    {
                        Parameters = [o.RoleValue.ToString()]
                    }).ToArray()
                });

                await Task.Delay(300);
            }
            //    var reply = LanguageHelper.GetLocaleString(team.Key.ToString(), null) + ":\n";

            //    foreach (var role in team)
            //    {
            //        reply += $"/about{role.GetName()} - {role.GetDescription()}\n";
            //    }
            //    try
            //    {
            //        await command.User.Platform.SendMessageToUser(command.User, new GameMessage(reply));
            //    }
            //    catch
            //    {

            //        var group = db.GetChannelGroup(command.Channel);
            //var lang = group?.Language ?? null;

            //var reply = "";

            //reply += "/AboutVillager - " + LanguageHelper.GetLocaleString("Villager", lang) + "\n";
            //reply += "/AboutWolf - " + LanguageHelper.GetLocaleString("Wolf", lang) + "\n";
            //reply += "/aboutDrunk - " + LanguageHelper.GetLocaleString("Drunk", lang) + "\n";
            //reply += "/aboutSeer - " + LanguageHelper.GetLocaleString("Seer", lang) + "\n";
            //reply += "/aboutCursed - " + LanguageHelper.GetLocaleString("Cursed", lang) + "\n";
            //reply += "/aboutHarlot - " + LanguageHelper.GetLocaleString("Harlot", lang) + "\n";
            //reply += "/AboutBeholder - " + LanguageHelper.GetLocaleString("Beholder", lang) + "\n";
            //reply += "/aboutGunner - " + LanguageHelper.GetLocaleString("Gunner", lang) + "\n";
            //reply += "/aboutTraitor - " + LanguageHelper.GetLocaleString("Traitor", lang) + "\n";
            //reply += "/AboutGuardianAngel - " + LanguageHelper.GetLocaleString("GuardianAngel", lang) + "\n";

            //try
            //{
            //    await command.User.Platform.SendMessageToUser(command.User, new GameMessage(reply));
            //}
            //catch
            //{
            //    // TODO: ?
            //    //RequestPM(update.Message.Chat.Id);
            //    return;
            //}

            //await Task.Delay(300);

            //reply = "/aboutDetective - " + LanguageHelper.GetLocaleString("Detective", lang) + "\n";
            //reply += "/AboutApprenticeSeer - " + LanguageHelper.GetLocaleString("ApprenticeSeer", lang) + "\n";
            //reply += "/aboutCult - " + LanguageHelper.GetLocaleString("Cultist", lang) + "\n";
            //reply += "/AboutCultistHunter - " + LanguageHelper.GetLocaleString("CultistHunter", lang) + "\n";
            //reply += "/AboutWildChild - " + LanguageHelper.GetLocaleString("WildChild", lang) + "\n";
            //reply += "/aboutFool - " + LanguageHelper.GetLocaleString("Fool", lang) + "\n";
            //reply += "/aboutMason - " + LanguageHelper.GetLocaleString("Mason", lang) + "\n";
            //reply += "/AboutDoppelGanger - " + LanguageHelper.GetLocaleString("Doppelgänger", lang) + "\n";
            //reply += "/aboutCupid - " + LanguageHelper.GetLocaleString("Cupid", lang) + "\n";
            //reply += "/aboutHunter - " + LanguageHelper.GetLocaleString("Hunter", lang) + "\n";

            //try
            //{
            //    await command.User.Platform.SendMessageToUser(command.User, new GameMessage(reply));
            //}
            //catch
            //{
            //    // TODO: ?
            //    //RequestPM(update.Message.Chat.Id);
            //    return;
            //}

            //await Task.Delay(300);

            //reply = "/AboutSerialKiller - " + LanguageHelper.GetLocaleString("SerialKiller", lang) + "\n";
            //reply += "/aboutTanner - " + LanguageHelper.GetLocaleString("Tanner", lang) + "\n";
            //reply += "/aboutMayor - " + LanguageHelper.GetLocaleString("Mayor", lang) + "\n";
            //reply += "/aboutPrince - " + LanguageHelper.GetLocaleString("Prince", lang) + "\n";
            //reply += "/aboutSorcerer - " + LanguageHelper.GetLocaleString("Sorcerer", lang) + "\n";
            //reply += "/aboutClumsy - " + LanguageHelper.GetLocaleString("ClumsyGuy", lang) + "\n";
            //reply += "/aboutBlacksmith - " + LanguageHelper.GetLocaleString("Blacksmith", lang) + "\n";
            //reply += "/aboutAlphaWolf - " + LanguageHelper.GetLocaleString("AlphaWolf", lang) + "\n";
            //reply += "/aboutWolfCub - " + LanguageHelper.GetLocaleString("WolfCub", lang) + "\n";

            //try
            //{
            //    await command.User.Platform.SendMessageToUser(command.User, new GameMessage(reply));
            //}
            //catch
            //{
            //    // TODO: ?
            //    //RequestPM(update.Message.Chat.Id);
            //    return;
            //}

            //await Task.Delay(300);

            //reply = "/aboutSandman - " + LanguageHelper.GetLocaleString("Sandman", lang) + "\n";
            //reply += "/aboutOracle - " + LanguageHelper.GetLocaleString("Oracle", lang) + "\n";
            //reply += "/aboutWolfMan - " + LanguageHelper.GetLocaleString("WolfMan", lang) + "\n";
            //reply += "/aboutLycan - " + LanguageHelper.GetLocaleString("Lycan", lang) + "\n";
            //reply += "/aboutPacifist - " + LanguageHelper.GetLocaleString("Pacifist", lang) + "\n";
            //reply += "/aboutWiseElder - " + LanguageHelper.GetLocaleString("WiseElder", lang) + "\n";
            //reply += "/aboutThief - " + LanguageHelper.GetLocaleString("Thief", lang) + "\n";
            //reply += "/aboutTroublemaker - " + LanguageHelper.GetLocaleString("Troublemaker", lang) + "\n";
            //reply += "/AboutChemist - " + LanguageHelper.GetLocaleString("Chemist", lang) + "\n";
            //reply += "/aboutSnowWolf - " + LanguageHelper.GetLocaleString("SnowWolf", lang) + "\n";

            //try
            //{
            //    await command.User.Platform.SendMessageToUser(command.User, new GameMessage(reply));
            //}
            //catch
            //{
            //    // TODO: ?
            //    //RequestPM(update.Message.Chat.Id);
            //    return;
            //}

            //await Task.Delay(300);

            //reply = "/aboutGraveDigger - " + LanguageHelper.GetLocaleString("GraveDigger", lang) + "\n";
            //reply += "/aboutArsonist - " + LanguageHelper.GetLocaleString("Arsonist", lang) + "\n";
            //reply += "/aboutAugur - " + LanguageHelper.GetLocaleString("Augur", lang) + "\n";
            //reply += "/AboutChef - " + LanguageHelper.GetLocaleString("Chef", lang) + "\n";
            //reply += "/aboutBarkeep - " + LanguageHelper.GetLocaleString("Barkeep", lang) + "\n";

            //try
            //{
            //    await command.User.Platform.SendMessageToUser(command.User, new GameMessage(reply));
            //}
            //catch
            //{
            //    // TODO: ?
            //    //RequestPM(update.Message.Chat.Id);
            //    return;
            //}
        }

        public async Task ProcessCommand(AboutCommand command, IGamePlatform platform)
        {
            var roleTypes = ReflectionHelper.GetTypesImplementingAbstract<PlayerRole>();
            var roles = roleTypes.Select(t => (PlayerRole)ActivatorUtilities.CreateInstance(this.ServiceProvider, t)).OrderBy(o => nameof(o)).ToList();

            var role = roles.FirstOrDefault(o => o.RoleValue.ToString().Equals(command.RoleName));

            using var db = new WWCoreContext();
            var player = db.GetPlayer(command.User);

            await command.User.Platform.SendMessageToUser(command.User, 
                new GameMessage(role.GetRoleDescription(player?.Language)));
        }
    }
}
