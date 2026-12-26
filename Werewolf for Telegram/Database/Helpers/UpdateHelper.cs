using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Werewolf.Interfaces;

namespace Werewolf.Database.Helpers
{
    public static class UpdateHelper
    {
        private static readonly IMemoryCache AdminCache = new MemoryCache(new MemoryCacheOptions());

        private static Int64[] Devs =
        {
            129046388,  //Para
            133748469,  //reny
            142032675,  //Para 2
            295152997,  //Ludwig
            106665913,  //Jeff
            1430807001, //reny2
        };

        private static Int64[] LangAdmins =
        {
            267376056,  //Florian
            654995039,  //Cordarion
        };

        [Obsolete]
        public static Boolean IsGlobalAdmin(Int64 userId)
        {
            return false;
        }

        [Obsolete]
        public static Boolean IsLangAdmin(Int64 userId)
        {
            return false;
        }

        [Obsolete]
        public static Boolean IsDev(Int64 userId)
        {
            return false;
        }

        [Obsolete]
        public static Boolean IsGroupAdmin(Int64 userId, Int64 channelId)
        {
            return false;
        }

        public static Boolean IsGlobalAdmin(IUser user)
        {
            using (var db = new WWCoreContext())
            {
                var dbUser = db.Players.FirstOrDefault(o => o.PlatformId == user.PlatformId && o.PlatformName == user.PlatformName);

                if (dbUser == null)
                    return false;

                return db.Admins.Any(x => x.UserId == dbUser.Id);
            }
        }

        public static Boolean IsLangAdmin(IUser user)
        {
            return LangAdmins.Contains(user.PlatformId);
        }

        public static Boolean IsDev(IUser user)
        {
            return Devs.Contains(user.PlatformId);
        }

        public static async Task<Boolean> IsChannelAdmin(IUser user, IChannel channel)
        {
            String itemIndex = $"{channel.Platform.PlatformName}-{channel.Id}-{user.PlatformId}";

            if (!AdminCache.TryGetValue(itemIndex, out Boolean isAdmin))
            {
                try
                {
                    isAdmin = await user.Platform.IsUserChannelAdministrator(user, channel);
                    AdminCache.Set(itemIndex, isAdmin, new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                    });
                }
                catch
                {
                    return false;
                }

            }

            return isAdmin;
        }
    }
}

