using Werewolf.Interfaces;
using System;
using System.Text.Json;

namespace Werewolf.Commands
{
    /// <summary>
    /// Base class for commands/action responses transmitted from the Controller to a Node
    /// </summary>
    public abstract class NodeCommandMessage
    {
        public String JType { get; }

        /// <summary>
        /// Whether the message is addressed to the node itself or to a game.
        /// Defaults to Game because thats used the most.
        /// </summary>
        public virtual NodeMessageDestination Destination { get; } = NodeMessageDestination.Game;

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

        public NodeCommandMessage()
        {
            this.JType = this.GetType().Name;
        }

        public NodeCommandMessage(UserInfo user, ChannelInfo channel) : this()
        {
            this.User = user;
            this.Channel = channel;
        }

        public NodeCommandMessage(UserInfo user, ChannelInfo channel, Object source) : this(user, channel)
        {
            this.SetSource(source);
        }

        public NodeCommandMessage(IUser user, IChannel channel) : this(UserInfo.Create(user), ChannelInfo.Create(channel))
        {
        }

        public NodeCommandMessage(IUser user, IChannel channel, Object source) : this(UserInfo.Create(user), ChannelInfo.Create(channel))
        {
            this.SetSource(source);
        }

        public NodeCommandMessage(Object source) : this()
        {
            this.SetSource(source);
        }

        public void SetSource<T>(T source) where T : class
        {
            if (source != null)
                this.Source = JsonSerializer.Serialize(source, source.GetType());
        }
    }

    public enum NodeMessageDestination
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
