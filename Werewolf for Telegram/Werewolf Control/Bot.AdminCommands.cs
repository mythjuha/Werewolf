using Werewolf.Database;
using Werewolf;
using Werewolf.Commands.AdminCommands;
using Werewolf.Enumerations;
using Werewolf.Helpers;
using Werewolf.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;
using Telegram.Bot.Types.Enums;
using Werewolf.Control.Helpers;

namespace Werewolf.Control
{
    internal partial class Bot : IGameCommandListener<ToggleRoleCommand>, 
        IGameCommandListener<ValidateRolesCommand>,
        IGameCommandListener<SmiteCommand>
    {
        public async Task ProcessCommand(ToggleRoleCommand command, IGamePlatform platform)
        {
			using var db = new WWCoreContext();

			var grp = db.Groups.FirstOrDefault(o => o.PlatformId == command.Channel.Id);

			if (grp == null)
			{
				await command.User.Platform.SendMessageToUser(command.User, new GameMessage("No group found for the current channel")
				{
					ReplySource = command.Source
				});

				return;
			}

			// TODO: Check admin privelesges
			//if (!UpdateHelper.IsGroupAdmin(query.From.Id, grp.GroupId) && !UpdateHelper.IsGlobalAdmin(query.From.Id))
			//{
			//	StaticBot.Api.EditMessageReplyMarkupAsync(chatId: query.Message.Chat.Id, messageId: query.Message.MessageId).Wait();
			//	return;
			//}

			var disabledRoles = (IRole)(grp.RoleFlags ?? 0);

			switch (command.RoleParameter)
			{
				case "enableall":
					disabledRoles = IRole.VALID; // Enable all roles and turn the "VALID" flag on
					break;
				case "disableall":
					disabledRoles = IRole.None;

					foreach (var disRole in RoleConfigHelper.GetRoles().Where(x => x.GetRoleAttribute().CanBeDisabled))
					{
						disabledRoles |= disRole; // Disable all roles that can be disabled
					}

					break;
				default:
                    if (!Enum.TryParse<IRole>(command.RoleParameter, out var role))
                    {
                        await command.User.Platform.SendMessageToUser(command.User, new GameMessage("Invalid role parameter")
                        {
                            ReplySource = command.Source
                        });

                        return;
                    }

					disabledRoles ^= role; // Toggle the role
					disabledRoles &= ~IRole.VALID; // Remove the "VALID" flag
					break;
			}

			disabledRoles &= ~IRole.Wolf;
			disabledRoles &= ~IRole.Villager;
			disabledRoles &= ~IRole.Spumpkin; // Make SURE ww, vg and special are not disabled

			grp.RoleFlags = (long)disabledRoles;

			db.SaveChanges();

			//await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("RoleConfigInfo", grp.Language))
			//{
			//	ReplySource = command.Source
			//});

            var actions = MenuBuilder.GetRoleConfigMenu(command.Channel);

            await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("RoleConfigInfo", grp.Language))
            {
                Actions = actions.ToArray(),
                ReplySource = command.Source
            });
        }

		public async Task ProcessCommand(ValidateRolesCommand command, IGamePlatform platform)
        {
            using var db = new WWCoreContext();

            var grp = db.Groups.FirstOrDefault(o => o.PlatformId == command.Channel.Id);

            if (grp == null)
            {
                await command.User.Platform.SendMessageToUser(command.User, new GameMessage("No group found for the current channel")
                {
                    ReplySource = command.Source
                });

                return;
            }

            // TODO: Check admin privelesges
            //if (!UpdateHelper.IsGroupAdmin(query.From.Id, grp.GroupId) && !UpdateHelper.IsGlobalAdmin(query.From.Id))
            //{
            //	StaticBot.Api.EditMessageReplyMarkupAsync(chatId: query.Message.Chat.Id, messageId: query.Message.MessageId).Wait();
            //	return;
            //}

            var disabledRoles = (IRole)(grp.RoleFlags ?? 0);

            disabledRoles = (IRole)(grp.RoleFlags ?? 0);
            disabledRoles &= ~IRole.Wolf;
            disabledRoles &= ~IRole.Villager;
            disabledRoles &= ~IRole.Spumpkin; // Make SURE ww, vg and special are not disabled

            bool valid = GameBalancing.TryBalance(disabledRoles, grp.MaxPlayers ?? 35);

            if (valid)
            {
                disabledRoles |= IRole.VALID; // Add the "VALID" flag

                await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("RoleConfigValid", grp.Language))
                {
                    ReplySource = command.Source
                });
            }
            else
            {
                disabledRoles &= ~IRole.VALID; // Remove the "VALID" flag

                await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("RoleConfigInvalid", grp.Language))
                {
                    ReplySource = command.Source
                });
            }

            grp.RoleFlags = (long)disabledRoles;
            db.SaveChanges();

            //var actions = MenuBuilder.GetRoleConfigMenu(command.Channel);

            //await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("RoleConfigInfo", grp.Language))
            //{
            //    Actions = actions.ToArray()
            //});
        }

        public Task ProcessCommand(SmiteCommand command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());

            //if (u.Message.ReplyToMessage == null)
            //{
            //    Bot.Send(GetLocaleString("MustReplySmite",GetLanguage(u.Message.Chat.Id)).ToBold(), u.Message.Chat.Id);
            //    return;
            //}

            ////check for reply
            //if (u.Message.ReplyToMessage != null)
            //    //smite sender
            //    StaticBot.GetGroupNodeAndGame(u.Message.Chat.Id)?.SmitePlayer(u.Message.ReplyToMessage.From.Id);

            ////get the names to smite
            //foreach (var e in u.Message.Entities)
            //{
            //    switch (e.Type)
            //    {
            //        case MessageEntityType.Mention:
            //            //get user
            //            var username = u.Message.Text.Substring(e.Offset + 1, e.Length - 1);
            //            using (var db = new WWCoreContext())
            //            {
            //                var id = db.Players.FirstOrDefault(x => x.UserName == username)?.PlatformId ?? 0;
            //                if (id != 0)
            //                    StaticBot.GetGroupNodeAndGame(u.Message.Chat.Id)?.SmitePlayer(id);
            //            }
            //            break;
            //        case MessageEntityType.TextMention:
            //            StaticBot.GetGroupNodeAndGame(u.Message.Chat.Id)?.SmitePlayer(e.User.Id);
            //            break;
            //    }
            //}

            //if (long.TryParse(args[1], out long did))
            //    StaticBot.GetGroupNodeAndGame(u.Message.Chat.Id)?.SmitePlayer(did);
        }
    }
}
