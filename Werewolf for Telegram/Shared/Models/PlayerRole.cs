using Werewolf.Enumerations;
using Werewolf.Helpers;

namespace Werewolf.Models
{
    public abstract class PlayerRole
    {
        public abstract IRole RoleValue { get; }
        public abstract Team Team { get; }

        public string GetRoleDescription(string language)
        {
            return LanguageHelper.GetLocaleString($"About{this.GetType().Name}", language);
        }
    }
}
