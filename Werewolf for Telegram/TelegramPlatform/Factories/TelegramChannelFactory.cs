using Werewolf.Interfaces;

namespace Werewolf.Telegram.Factories
{
    public class TelegramChannelFactory : IChannelFactory<TelegramChannel>
    {
        public IChannel GetChannel(Int64 channelId, string channelName)
        {
            throw new NotImplementedException();
        }
    }
}
