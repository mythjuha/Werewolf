using Werewolf.Commands;
using Werewolf.Interfaces;

namespace Werewolf.Control.Extensions
{
    internal static class TcpNodeMessageExtensions
    {
        public static T Configure<T>(this T message, IUser user, IChannel channel) where T: NodeCommandMessage
        {
            message.User = UserInfo.Create(user);
            message.Channel = ChannelInfo.Create(channel);

            return message;
        }
    }
}
