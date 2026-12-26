using Werewolf.Commands;
using Werewolf.Interfaces;

namespace Werewolf.Discord.Model
{
    public class DiscordUser: IUser
    {
        public String Name { get; }
        public String PlatformName => Werewolf.Discord.Platform.Name;
        public Int64 PlatformId { get; }

        public IGamePlatform Platform { get; }

        internal NetCord.User? User { get; set; }

        internal NetCord.DMChannel? DMChannel { get; set; }

        public UInt64 DiscordId => Convert.ToUInt64(this.PlatformId);

        public DiscordUser(Platform platform, Int64 platformId, String name)
        {
            this.Platform = platform;
            this.PlatformId = platformId;
            this.Name = name;
        }

        public DiscordUser(IGamePlatform platform, NetCord.User user, NetCord.DMChannel? dmChannel = null)
        {
            this.Platform = platform;
            this.PlatformId = Convert.ToInt64(user.Id); 
            this.Name = user.GlobalName ?? user.Username ?? String.Empty;

            this.User = user;
            this.DMChannel = dmChannel;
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
