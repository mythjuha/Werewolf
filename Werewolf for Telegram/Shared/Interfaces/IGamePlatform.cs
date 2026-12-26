using System;
using System.Collections;
using System.IO;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Werewolf.Interfaces
{
    public interface IGamePlatform
    {
        public String PlatformName { get; }

        public IChannelFactory ChannelFactory { get; }
        public IMessageFactory MessageFactory { get; }
        public IUserFactory UserFactory { get; }
        public ICallbackSourceFactory CallbackSourceFactory { get; }

        public Int32 MessagesSent { get; }
        public IChannel ErrorChannel { get; }
        public IChannel DebugChannel { get; }

        public Task<IUser> GetBotInformation();

        public Task<IMessage> SendMessageToChannel(IChannel channel, IMessage message);
        public Task<IMessage> SendMessageToUser(IUser user, IMessage message);
        public Task<IMessage> ModifyMessage(IChannel channel, IMessage message);
        public Task<IMessage> ModifyPlayerMessage(IUser user, IMessage message);
        public Task DeleteMessageFromChannel(IChannel channel, IMessage message);
        public Task<Boolean> IsUserChannelAdministrator(IUser user, IChannel channel);

        public Task<Int32> GetChannelMemberCount(IChannel channel);
        public Task LeaveChannel(IChannel channel);

        public String GetUserHandle(IUser user);
        public Task SendDocumentToChannel(IChannel channel, String fileName, Stream fileStream, ICallbackSource source);
    }

    public interface IGamePlatform<Channel, Message, User, CallbackSource>: IGamePlatform where Channel : IChannel where Message : IMessage where User : IUser where CallbackSource : ICallbackSource
    {

    }

    public abstract class GamePlatform<Channel, Message, User, CallbackSource> : IGamePlatform<Channel, Message, User, CallbackSource> where Channel : IChannel where Message : IMessage where User : IUser where CallbackSource : ICallbackSource
    {
        public abstract String PlatformName { get; }
        public abstract IChannelFactory ChannelFactory { get; }
        public abstract IMessageFactory MessageFactory { get; }
        public abstract IUserFactory UserFactory { get; }
        public abstract ICallbackSourceFactory CallbackSourceFactory { get; }

        public abstract IChannel ErrorChannel { get; }
        public abstract IChannel DebugChannel { get; }

        public Int32 MessagesSent { get; protected set; }

        public abstract Task<IUser> GetBotInformation();
        protected abstract Task<IMessage> SendMessageToChannel(Channel channel, IMessage message);
        protected abstract Task<IMessage> SendMessageToUser(User user, IMessage message);
        protected abstract Task<IMessage> ModifyMessage(Channel channel, Message message);
        protected abstract Task<IMessage> ModifyPlayerMessage(User user, Message message);
        protected abstract Task DeleteMessageFromChannel(Channel channel, Message message);
        protected abstract Task<Int32> GetChannelMemberCount(Channel channel);
        protected abstract Task LeaveChannel(Channel channel);
        public abstract String GetUserHandle(IUser user);
        public abstract Task<Boolean> IsUserChannelAdministrator(User user, Channel channel);

        public async Task<IMessage> SendMessageToChannel(IChannel channel, IMessage message)
        {
            if (!(channel is Channel platformChannel))
                throw new ArgumentException($"Channel must be a {typeof(Channel).Name}", nameof(channel));

            return await this.SendMessageToChannel(platformChannel, message);
        }   

        public async Task<IMessage> SendMessageToUser(IUser user, IMessage message)
        {
            if (!(user is User platformUser))
                throw new ArgumentException($"User must be a {typeof(User).Name}", nameof(user));

            return await this.SendMessageToUser(platformUser, message);
        }

        public async Task<IMessage> ModifyMessage(IChannel channel, IMessage message)
        {
            if (!(channel is Channel platformChannel))
                throw new ArgumentException($"Channel must be a {typeof(Channel).Name}", nameof(channel));

            if (!(message is Message platformMessage))
                throw new ArgumentException($"Message must be a {typeof(Message).Name}", nameof(message));

            return await this.ModifyMessage(platformChannel, platformMessage);
        }

        public async Task<IMessage> ModifyPlayerMessage(IUser user, IMessage message)
        {
            if (!(user is User platformUser))
                throw new ArgumentException($"User must be a {typeof(User).Name}", nameof(user));

            if (!(message is Message platformMessage))
                throw new ArgumentException($"Message must be a {typeof(Message).Name}", nameof(message));

            return await this.ModifyPlayerMessage(platformUser, platformMessage);
        }

        public async Task DeleteMessageFromChannel(IChannel channel, IMessage message)
        {
            if (!(channel is Channel platformChannel))
                throw new ArgumentException($"Channel must be a {typeof(Channel).Name}", nameof(channel));

            if (!(message is Message platformMessage))
                throw new ArgumentException($"Message must be a {typeof(Message).Name}", nameof(message));

            await this.DeleteMessageFromChannel(platformChannel, platformMessage);
        }

        public async Task<Int32> GetChannelMemberCount(IChannel channel)
        {
            if (!(channel is Channel platformChannel))
                throw new ArgumentException($"Channel must be a {typeof(Channel).Name}", nameof(channel));

            return await this.GetChannelMemberCount(platformChannel);
        } 

        public Task LeaveChannel(IChannel channel)
        {
            if (!(channel is Channel platformChannel))
                throw new ArgumentException($"Channel must be a {typeof(Channel).Name}", nameof(channel));

            return this.LeaveChannel(platformChannel);
        }

        public Task<Boolean> IsUserChannelAdministrator(IUser user, IChannel channel)
        {
            if (!(user is User platformUser))
                throw new ArgumentException($"User must be a {typeof(User).Name}", nameof(user));

            if (!(channel is Channel platformChannel))
                throw new ArgumentException($"Channel must be a {typeof(Channel).Name}", nameof(channel));

            return this.IsUserChannelAdministrator(platformUser, platformChannel);
        }

        public virtual Task SendDocumentToChannel(IChannel channel, String fileName, Stream fileStream, ICallbackSource source)
        {
            throw new NotImplementedException();
        }
    }
}
