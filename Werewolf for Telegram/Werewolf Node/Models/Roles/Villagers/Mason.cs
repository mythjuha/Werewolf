using System.Linq;
using Werewolf.Database;
using Werewolf.Enumerations;
using Werewolf.Helpers;
using Werewolf.Models.Roles.Villagers;
using Werewolf.Node.Helpers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class MasonGameRole : GameRole<Mason>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;

        override public System.String GetRoleInfo(Game game)
        {
            var msg = LanguageHelper.GetLocaleString("RoleInfoMason", game.Language, game.FallbackLanguage);

            if (game.Players?.Count(x => x?.PlayerRole == IRole.Mason && !x.IsDead) > 1)
            {
                msg += " " + LanguageHelper.GetLocaleString("MasonTeam", game.Language, game.FallbackLanguage, game.Players.Where(x => x.PlayerRole == IRole.Mason && !x.IsDead).Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next)).Trim();
            }

            return msg;
        }
    }
}
