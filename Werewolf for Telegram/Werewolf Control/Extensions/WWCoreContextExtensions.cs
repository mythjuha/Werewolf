using Database;
using System;
using System.Linq;
using Shared.Interfaces;

namespace Werewolf_Control.Extensions
{
    public static class WWCoreContextExtensions
    {
        internal static Player GetPlayer(this WWCoreContext db, Int64 platformId, IGamePlatform platform)
        {
            return db.Players.FirstOrDefault(x => x.PlatformName == platform.PlatformName && x.PlatformId == platformId);
        }

        internal static Group GetChannelGroup(this WWCoreContext db, Int64 platformId, IGamePlatform platform)
        {
            // TODO: Add platform to DB Group
            return db.Groups.FirstOrDefault(x => x.GroupId == platformId); // x.PlatformName == platform.PlatformName &&
        }
    }
}
