using Werewolf.Database;
using System;
using System.Linq;
using Werewolf.Interfaces;
using Werewolf.Control.Helpers;

namespace Werewolf.Control.Extensions
{
    public static class WWCoreContextExtensions
    {
        internal static Player GetPlayer(this WWCoreContext db, IUser user)
        {
            var player = db.Players.FirstOrDefault(x => (x.Platform == null || x.Platform == user.PlatformName) && x.PlatformId == user.PlatformId);

            if (player != null && player.Platform == null)
            {
                player.Platform = user.PlatformName;
                db.SaveChanges();
            }

            return player;
        }

        internal static Group GetChannelGroup(this WWCoreContext db, IChannel channel, Boolean createIfNotExists = false, String createdBy = null)
        {
            var group = db.Groups.FirstOrDefault(x => x.Platform == channel.Platform.PlatformName && x.PlatformId == channel.Id);

            if (group == null && createIfNotExists)
            {
                group = new Group
                {
                    PlatformId = channel.Id,
                    Platform = channel.Platform.PlatformName,
                    Name = channel.Name,
                    Language = "English",
                    BotInGroup = true,
                    ShowRoles = true,
                    Mode = "Player",
                    DayTime = Settings.TimeDay,
                    LynchTime = Settings.TimeLynch,
                    NightTime = Settings.TimeNight,
                    AllowFool = true,
                    AllowTanner = true,
                    AllowCult = true,
                    DisableFlee = false,
                    MaxPlayers = 35,
                    CreatedBy = createdBy,
                    AllowExtend = false,
                    MaxExtend = 60,
                    EnableSecretLynch = false,
                    ShowRolesEnd = "All",
                    Flags = (long)(GroupDefaults.LoadDefaults())
                };

                db.Groups.Add(group);
                db.SaveChanges();
            }

            return group;
        }
    }
}
