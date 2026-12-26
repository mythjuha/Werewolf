using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using Werewolf.Enumerations;

namespace Werewolf.Discord.Providers
{
    internal class ToggleRoleProvider : IAutocompleteProvider<AutocompleteInteractionContext>
    {
        public ValueTask<IEnumerable<ApplicationCommandOptionChoiceProperties>?> GetChoicesAsync(
            ApplicationCommandInteractionDataOption option,
            AutocompleteInteractionContext context)
        {
            var roles = Enum.GetValues<IRole>().Where(o => o.GetRoleAttribute() != null && o.GetRoleAttribute().CanBeDisabled).OrderBy(o => o.ToString()).ToList();
            var choices = roles.Select(o => new KeyValuePair<String, String>(((Int64)o).ToString(), o.ToString())).ToList();

            choices.Insert(0, new("disableall", "Disable all"));
            choices.Insert(0, new("enableall", "Enable all"));
            
            // Get what the user has currently typed into the field
            string input = option.Value!.ToLower();

            // Filter results dynamically (maximum of 25 choices allowed by Discord)
            choices = choices.Where(o => o.Value.ToLower().Contains(input))
                .Take(25)
                .ToList();

            return new ValueTask<IEnumerable<ApplicationCommandOptionChoiceProperties>?>(choices.Select(o => new ApplicationCommandOptionChoiceProperties(o.Value, o.Key)));
        }
    }
}
