using Werewolf.Commands;
using Werewolf.Interfaces;

namespace Werewolf.Discord.Model
{
    public class DiscordChannel: IChannel
    {
        public Int64 Id { get; }
        public String? Name { get; }
        public IGamePlatform Platform { get; }

        public NetCord.Channel? Channel { get; set; }
        public UInt64 DiscordId => Convert.ToUInt64(this.Id);


        public DiscordChannel(Platform platform, Int64 channelId, String? name)
        {
            this.Platform = platform;
            this.Id = channelId;
            this.Name = name;
        }

        public DiscordChannel(Platform platform, NetCord.Channel channel)
        {
            this.Platform = platform;
            this.Channel = channel;
            this.Id = Convert.ToInt64(channel.Id);

            if (channel is NetCord.INamedChannel namedChannel)
                this.Name = namedChannel.Name;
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
