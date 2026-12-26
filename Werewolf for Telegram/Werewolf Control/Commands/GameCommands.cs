using System;
using Telegram.Bot.Types;
using Werewolf.Database;
using Werewolf.Extensions;
using Command = Werewolf.Control.Attributes.Command;

#pragma warning disable IDE0060 // Remove unused parameter

namespace Werewolf.Control
{
    public static partial class Commands
    {

        [Command(Trigger = "stopwaiting", Blockable = true)]
        public static void StopWaiting(Update update, string[] args)
        {
            long groupid = 0;
            string groupname = "";
            if (update.Message.Chat.Id < 0) //it's a group
            {
                groupid = update.Message.Chat.Id;
                groupname = update.Message.Chat.Title;
            }
            else if (args.Length >= 2 && !String.IsNullOrEmpty(args[1])) {
                using (var db = new WWCoreContext())
                {
                    var grp = GetGroup(args[1], db);
                    groupid = grp?.GroupId ?? 0;
                    groupname = grp?.Name ?? "";
                }
            }

            if (groupid == 0)
            {
                Send(GetLocaleString("GroupNotFound", GetLanguage(update.Message.From.Id)), update.Message.Chat.Id);
                return;
            }

            using (var db = new WWCoreContext())
                db.ExecuteSql($"DELETE FROM NotifyGame WHERE GroupId = {groupid} AND UserId = {update.Message.From.Id}");

            Send(GetLocaleString("DeletedFromWaitList", GetLanguage(update.Message.From.Id), groupname.ToBold()), update.Message.From.Id);
        }
    }
}

