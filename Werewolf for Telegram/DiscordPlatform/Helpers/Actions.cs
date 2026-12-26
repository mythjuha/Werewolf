using Microsoft.Extensions.Logging.Abstractions;
using NetCord;
using NetCord.Rest;
using Werewolf.Commands;

namespace Werewolf.Discord.Helpers
{
    internal class Actions
    {
        internal static IEnumerable<IMessageComponentProperties> BuildMessageCommands(ActionRequest[] actions)
        {
            if (actions == null || actions.Length == 0)
                return Array.Empty<IMessageComponentProperties>();

            var commandActions = BuildCommandActions(actions.OfType<CommandActionRequest>());
            var optionActions = BuildOptionActions(actions.OfType<SelectionActionRequest>());

            return commandActions.Union(optionActions).ToList();
        }

        private static IEnumerable<IMessageComponentProperties> BuildCommandActions(IEnumerable<CommandActionRequest> actions)
        {
            if (actions == null || !actions.Any())
                return Array.Empty<IMessageComponentProperties>();

            var actionRows = new List<ActionRowProperties>();
            var currentRow = new ActionRowProperties();

            actionRows.Add(currentRow);
            Int32 rowCounter = 1;

            Int32 actionCounter = 0;

            foreach (var action in actions)
            {
                if (action == null)
                    continue;

                if (actionCounter == 5)
                {
                    if (rowCounter == 5)
                        break; // Only 5 rows allowed on discord

                    rowCounter++;
                    actionCounter = 0;
                    currentRow = new ActionRowProperties();
                    actionRows.Add(currentRow);
                }

                currentRow.AddComponents(new ButtonProperties(String.Join(":", [action.Id, ..(action?.Parameters?.Select(o => o == null ? "NULL" : o) ?? [])]), action.CommandText, action.Icon == null ? null : EmojiProperties.Standard(action.Icon), ButtonStyle.Primary));

                actionCounter++;

                if (action.TerminateCollection)
                {
                    if (rowCounter == 5)
                        break; // Only 5 rows allowed on discord

                    rowCounter++;

                    actionCounter = 0;
                    currentRow = [];
                    actionRows.Add(currentRow);

                    continue;
                }
            }

            return actionRows;

            //    new ButtonProperties(InitiateSignUpComponent.Id, "Sign up", EmojiProperties.Standard("👋"), ButtonStyle.Primary),
            //    new ButtonProperties(InitiateSignUpComponent.ReserveId, "Reserve", EmojiProperties.Standard("⏳"), ButtonStyle.Secondary),
            //    new ButtonProperties(UnregisterComponent.Id, "Leave", EmojiProperties.Standard("❌"), ButtonStyle.Danger),
        }

        private static IEnumerable<IMessageComponentProperties> BuildOptionActions(IEnumerable<SelectionActionRequest> actions)
        {
            if (actions == null || !actions.Any())
                yield break;

            foreach (var action in actions)
            {
                var menu = new StringMenuProperties(action.Id)
                {
                    //Placeholder = "Select a player",
                    MinValues = 1,
                    MaxValues = 1,
                    Options = action.Options.Select(o => new StringMenuSelectOptionProperties(o.Label, o.Value ?? "NULL")
                    {
                        Description = o.Description,
                        Emoji = String.IsNullOrWhiteSpace(o.Icon) ? null : EmojiProperties.Standard(o.Icon)
                    })
                };

                yield return menu;
            }
        }
    }
}
