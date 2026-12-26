using Werewolf.Commands;
using Werewolf.Interfaces;

namespace Werewolf.Bot.Platform
{
    public class BotUser : IUser
    {
        public String Name { get; }
        public String PlatformName => Werewolf.Bot.Platform.Platform.Name;
        public Int64 PlatformId { get; }
        public IGamePlatform Platform { get; }

        public BotUser(Platform platform, Int64 platformId, String name)
        {
            this.Platform = platform;
            this.PlatformId = platformId;
            this.Name = name;
        }

        public Boolean Equals(IUser? other)
        {
            if (other == null)
                return false;

            return this.PlatformName == other.PlatformName && this.PlatformId == other.PlatformId;
        }

        public Boolean Equals(UserInfo? other)
        {
            if (other == null)
                return false;

            return this.PlatformName == other.PlatformName && this.PlatformId == other.PlatformId;
        }
    }
}
