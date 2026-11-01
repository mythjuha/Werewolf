using System;
using System.Threading.Tasks;

namespace Shared.Interfaces
{
    public interface IGamePlatform
    {
        public Int32 MessagesSent { get; }
        public IChannel ErrorChannel { get; }
        public IChannel DebugChannel { get; }

        public Task<IUser> GetCurrentUser();

        public IMessage SendMessageToChannel(IChannel channel, IMessage message);
        public IMessage SendMessageToUser(IUser user, IMessage message);
        public IMessage ModifyMessage(IChannel channel, IMessage message);
        public void DeleteMessageFromChannel(IChannel channel, IMessage message);

        public Int32 GetChannelMemberCount(IChannel channel);
    }

    public interface IGamePlatform<Channel, Message, User>: IGamePlatform where Channel : IChannel where Message : IMessage where User : IUser
    {

    }
}
