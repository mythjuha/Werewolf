using Shared.Commands;
using Shared.Interfaces;
using System.Text.Json.Serialization;
using Telegram.Bot.Types;

namespace TelegramPlatform
{
    public class TelegramUser: IUser
    {
        public String Name { get; set; }
        public String PlatformName => TelegramPlatform.Platform.Name;
        public Int64 PlatformId { get; set; }

        public User? User { get; }

        public IGamePlatform Platform { get; }

        public TelegramUser(Platform platform, Int64 platformId, String name)
        {
            this.Platform = platform;
            this.PlatformId = platformId;
            this.Name = name;
        }

        public TelegramUser(Platform platform, User user)
        {
            this.Platform = platform;
            this.PlatformId = user.Id;
            this.Name = user.Username ?? $"{user.FirstName} {user.LastName}".Trim();

            this.User = user;
            //this.DMChannel = dmChannel;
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
