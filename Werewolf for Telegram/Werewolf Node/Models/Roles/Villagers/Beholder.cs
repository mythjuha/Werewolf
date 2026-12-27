using System.Linq;
using Werewolf.Database;
using Werewolf.Enumerations;
using Werewolf.Helpers;
using Werewolf.Models.Roles.Villagers;
using Werewolf.Node.Helpers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class BeholderGameRole : GameRole<Beholder>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;

        public override System.String GetRoleInfo(Game game)
        {
            var seer = game.Players?.FirstOrDefault(x => x.PlayerRole == IRole.Seer && !x.IsDead);

            var msg = LanguageHelper.GetLocaleString("RoleInfoBeholder", game.Language, game.FallbackLanguage);

            if (seer != null)
                msg += LanguageHelper.GetLocaleString("BeholderSeer", game.Language, game.FallbackLanguage, $"{seer.GetName()}");
            else
                msg += "  " + LanguageHelper.GetLocaleString("NoSeer", game.Language, game.FallbackLanguage);

            return msg;
        }
    }
}
