using Shared.Interfaces;
using System;
using System.Text.Json;

namespace Shared.Commands
{
    /// <summary>
    /// Base class for commands/action responses transmitted from the Controller to a Node
    /// </summary>
    public abstract class NodeCallback
    {
        public String JType { get; }

        /// <summary>
        /// Is the target of this callback the node itself, for example for start-game commands, or a game, for example for player actions
        /// Defaults to Game because thats used the most
        /// </summary>
        public virtual CallBackDestination Destination { get; } = CallBackDestination.Game;

        /// <summary>
        /// The user who replied to an action
        /// </summary>
        public UserInfo User { get; set; }

        /// <summary>
        /// The channel in which the user replied to an action. This could be a DM channel!
        /// </summary>
        public ChannelInfo Channel { get; set; }

        /// <summary>
        /// JSON encoded source property that represents the source that was at the origin of the command/action/.... This can be used by platforms to modify how to reply to the action.
        /// </summary>
        /// </summary>
        public String Source { get; set; }

        public NodeCallback()
        {
            this.JType = this.GetType().Name;
        }

        public NodeCallback(UserInfo user, ChannelInfo channel) : this()
        {
            this.User = user;
            this.Channel = channel;
        }

        public NodeCallback(UserInfo user, ChannelInfo channel, Object source) : this(user, channel)
        {
            this.SetSource(source);
        }

        public NodeCallback(IUser user, IChannel channel) : this(UserInfo.Create(user), ChannelInfo.Create(channel))
        {
        }

        public NodeCallback(IUser user, IChannel channel, Object source) : this(UserInfo.Create(user), ChannelInfo.Create(channel))
        {
            this.SetSource(source);
        }

        public NodeCallback(Object source) : this()
        {
            this.SetSource(source);
        }

        public void SetSource<T>(T source) where T : class
        {
            if (source != null)
                this.Source = JsonSerializer.Serialize(source, source.GetType());
        }
    }

    public enum CallBackDestination
    {
        Node,
        Game
    }

    public class UserInfo
    {
        public String PlatformName { get; set; }
        public Int64 PlatformId { get; set; }
        public String Name { get; set; }

        public static UserInfo Create(IUser user)
        {
            return new() { PlatformName = user.PlatformName, PlatformId = user.PlatformId, Name = user.Name };
        }
    }

    public class ChannelInfo
    {
        public String PlatformName { get; set; }
        public Int64 PlatformId { get; set; }
        public String Name { get; set; }

        public static ChannelInfo Create(IChannel channel)
        {
            if (channel == null)
                return null;

            return new() { PlatformName = channel.Platform.PlatformName, PlatformId = channel.Id, Name = channel.Name };
        }
    }
}
