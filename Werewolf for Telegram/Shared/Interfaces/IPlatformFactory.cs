using Werewolf.Enumerations;
using System;

namespace Werewolf.Interfaces
{
    public interface IChannelFactory
    {
        IChannel GetChannel(Int64 channelId, String name);
    }

    public interface IChannelFactory<Channel>: IChannelFactory where Channel: IChannel
    {
    }

    public interface IMessageFactory
    {
        IMessage GetMessage(Int64 messageId);
        IMessage CreateMessage(String text);
        IMessage CreateMessage(String text, TextMode textMode);
    }

    public interface IMessageFactory<Message> : IMessageFactory where Message : IMessage
    {
    }

    public interface IUserFactory
    {
        IUser GetUser(Int64 userId, String username);
    }

    public interface IUserFactory<User> : IUserFactory where User : IUser
    {
    }

    public interface ICallbackSourceFactory
    {
        public ICallbackSource DeserializeSource(String source);
        public ICallbackSource DeserializeSource(ICallbackSource source) => source;
    }

    public interface ICallbackSourceFactory<Source> : ICallbackSourceFactory where Source : ICallbackSource
    {
    }
}
