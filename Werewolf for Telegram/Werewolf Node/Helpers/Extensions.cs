using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Werewolf.Node.Models;
using Werewolf.Interfaces;
using Werewolf.Extensions;
using Werewolf.Enumerations;
using Werewolf.Node.Enumerations;

namespace Werewolf.Node.Helpers
{
    public static class Extensions
    {
        public static String GetName(this IPlayer player, bool menu = false, bool dead = false)
        {
            var name = player.Name;

            String[] removeStrings = { "🥇", "🥈", "🥉", "💎", "📟", "🏅" };

            var end = "";
            name = name.TrimEnd(true, removeStrings);

            if (player.GifPack?.ShowBadge ?? false || (player.GifPack == null && player.DonationLevel >= 10))
            {
                if (player.DonationLevel >= 100)
                    end += " 🥇";
                else if (player.DonationLevel >= 50)
                    end += " 🥈";
                else if (player.DonationLevel >= 10)
                    end += " 🥉";
                if (player.Founder && player.PlatformId != 142032675 && player.PlatformId != 129046388)
                    end += "💎";
            }

            if (player.PlatformId == 142032675 || player.PlatformId == 129046388)
                end += "📟";

            name += end;

            if (menu)
                return name;

            if (!dead)
                return player.Platform.GetUserHandle(player.User); // $"<a href=\"tg://user?id={player.User.Id}\">{name.FormatHTML()}</a>";

            return name.ToBold(TextMode.Markdown);
        }

        /// <summary>
        /// if aliveOnly is false, in case of multiple same roles, this will return the first alive one, or, if no alive one, the one who died the most recently
        /// </summary>
        public static IPlayer GetPlayerForRole(this IEnumerable<IPlayer> players, IRole role, Boolean aliveOnly = true, IPlayer exceptPlayer = null)
        {
            return players?.OrderByDescending(x => x.TimeDied).FirstOrDefault(x => x.PlayerRole == role && (!aliveOnly || !x.IsDead) && x.PlatformId != exceptPlayer?.PlatformId);
        }

        public static IEnumerable<IPlayer> GetPlayersForRoles(this IEnumerable<IPlayer> players, IRole[] roles, Boolean aliveOnly = true, IPlayer exceptPlayer = null)
        {
            return players?.Where(x => roles.Contains(x.PlayerRole) && (!aliveOnly || !x.IsDead) && x.PlatformId != exceptPlayer?.PlatformId);
        }
    }
}
