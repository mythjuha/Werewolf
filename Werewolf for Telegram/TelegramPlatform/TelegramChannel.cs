using Shared.Interfaces;

namespace TelegramPlatform
{
    internal class TelegramChannel: IChannel
    {
        public Int64 ChannelId { get; }

        public TelegramChannel(Int64 channelId)
        {
            this.ChannelId = channelId;
        }
    }
}
