using System;

namespace Shared.Interfaces
{
    public interface IChannelFactory
    {
        IChannel GetChannel(Int64 channelId);
    }

    public interface IChannelFactory<Channel>: IChannelFactory where Channel: IChannel
    {
    }

    public interface IMessageFactory
    {
        IMessage GetMessage(String messageId);
    }

    public interface IMessageFactory<Message> : IMessageFactory where Message : IMessage
    {
    }

    public interface IUserFactory
    {
        IUser GetUser(Int32 userId);
    }

    public interface IUserFactory<User> : IUserFactory where User : IUser
    {
    }
}
