using Werewolf.Database;
using Werewolf.Commands;
using Werewolf.Commands.Actions.AdminActions;
using Werewolf.Enumerations;
using Werewolf.Helpers;
using Werewolf.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Werewolf.Control.Helpers
{
    internal class MenuBuilder
    {
        public static IEnumerable<ActionRequest> GetRoleConfigMenu(IChannel channel, bool addEnableAll = true, bool addDisableAll = true)
        {
            using var db = new WWCoreContext();

            var grp = db.Groups.FirstOrDefault(o => o.GroupId == channel.Id);

            if (grp == null)
                return null;

            var disabledRoles = (IRole)(grp.RoleFlags ?? 0);
            var buttons = new List<ActionRequest>();

            if (addEnableAll || addDisableAll)
            {
                if (addEnableAll)
                    buttons.Add(new ToggleRoleAction(LanguageHelper.GetLocaleString("EnableAllRoles", grp.Language), "✅")
                    {
                        Parameters = [channel.Id, "enableall"]
                    });

                if (addDisableAll)
                    buttons.Add(new ToggleRoleAction(LanguageHelper.GetLocaleString("DisableAllRoles", grp.Language), "❌") //,"âœ…")
                    {
                        Parameters = [channel.Id, "disableall"],
                        TerminateCollection = true,
                    });
            }

            foreach (IRole role in RoleConfigHelper.GetRoles().Where(o => o.GetRoleAttribute() != null && o.GetRoleAttribute().CanBeDisabled).OrderBy(o => disabledRoles.HasFlag(o)).ThenBy(o => o.ToString()).ToList())
            {
                var roleAttr = role.GetRoleAttribute();

                if (!roleAttr.CanBeDisabled)
                    continue;

                buttons.Add(new ToggleRoleAction($"{role.ToString()}", disabledRoles.HasFlag(role) ? "❌" : "✅")
                {
                    Parameters = [channel.Id, ((Int64)role).ToString()]
                });
            }

            // TODO: Support for paging?
            // TODO: Show status buttons

            return buttons;

            //var threeMenu = new List<InlineKeyboardButton[]>();
            //for (var i = 0; i < buttons.Count; i += 3)
            //{
            //    if (buttons.Count - 1 == i)
            //    {
            //        threeMenu.Add(new[] { buttons[i] });
            //    }
            //    else if (buttons.Count - 2 == i)
            //    {
            //        threeMenu.Add(new[] { buttons[i], buttons[i + 1] });
            //    }
            //    else
            //        threeMenu.Add(new[] { buttons[i], buttons[i + 1], buttons[i + 2] });
            //}

            //threeMenu.Add(new InlineKeyboardButton[]
            //{
            //    InlineKeyboardButton.WithCallbackData(GetLocaleString("EnableAllRoles", language), $"togglerole|{id}|enableall"),
            //    InlineKeyboardButton.WithCallbackData(GetLocaleString("DisableAllRoles", language), $"togglerole|{id}|disableall")
            //});

            //List<InlineKeyboardButton> lastRow = new List<InlineKeyboardButton>
            //{
            //    disabledRoles.HasFlag(IRole.VALID)
            //        ? InlineKeyboardButton.WithCallbackData(GetLocaleString("Valid", language), $"dummmy")
            //        : InlineKeyboardButton.WithCallbackData(GetLocaleString("Validate", language), $"validateroles|{id}"),

            //    InlineKeyboardButton.WithCallbackData(GetLocaleString("Back", language), $"{ConfigGroup.RoleConfig.ToString()}|{id}|back")
            //};

            //threeMenu.Add(lastRow.ToArray());

            //var menu = new InlineKeyboardMarkup(threeMenu.ToArray());
            //return menu;
        }
    }
}
