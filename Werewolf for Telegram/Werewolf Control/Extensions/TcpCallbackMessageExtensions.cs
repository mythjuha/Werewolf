using Shared.Commands;
using Shared.Interfaces;

namespace Werewolf_Control.Extensions
{
    internal static class TcpCallbackMessageExtensions
    {
        public static T Configure<T>(this T message, IUser user, IChannel channel) where T: NodeCallback
        {
            message.User = UserInfo.Create(user);
            message.Channel = ChannelInfo.Create(channel);

            return message;
        }
    }
}
