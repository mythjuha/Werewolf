using Shared.Interfaces;

namespace TelegramPlatform.Factories
{
    internal class TelegramChannelFactory : IChannelFactory<TelegramChannel>
    {
        public IChannel GetChannel(Int64 channelId)
        {
            throw new NotImplementedException();
        }
    }
}
