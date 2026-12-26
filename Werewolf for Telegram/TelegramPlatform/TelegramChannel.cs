using Werewolf.Commands;
using Werewolf.Interfaces;

namespace Werewolf.Telegram
{
    public class TelegramChannel: IChannel
    {
        public Int64 Id { get; }
        public String Name { get; }
        public IGamePlatform Platform { get; }

        public TelegramChannel(Platform platform, Int64 channelId, String name)
        {
            this.Platform = platform;
            this.Id = channelId;
            this.Name = name;
        }

        public Boolean Equals(IChannel? other)
        {
            if (other == null) return false;
            return this.Id == other.Id;
        }

        public Boolean Equals(ChannelInfo? other)
        {
            if (other == null) return false;
            return this.Id == other.PlatformId;
        }
    }
}
