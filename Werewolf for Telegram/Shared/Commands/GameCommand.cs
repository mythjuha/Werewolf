using Shared.Interfaces;
using System;
using System.Text.Json.Serialization;

namespace Shared.Commands
{
    /// <summary>
    /// Command or function call triggered by a user in the game platform
    /// </summary>
    public abstract class GameCommand
    {
        /// <summary>
        /// The game platform from which the command originated
        /// </summary>
        public IGamePlatform Platform { get; set; }

        /// <summary>
        /// The user that executed the command
        /// </summary>
        public IUser User { get; set; }

        /// <summary>
        /// The channel from which the user executed the command. Could be NULL depending on how the platform handles DM's
        /// </summary>
        public IChannel Channel { get; set; }

        /// <summary>
        /// Source command/action/... that was at the origin of the command. This can be used by platforms to modify how to reply to the action.
        /// </summary>
        public ICallbackSource Source { get; set; }


        [JsonIgnore]
        public virtual Boolean GroupAdminOnly { get; }

        [JsonIgnore]
        public virtual Boolean GlobalAdminOnly { get; }

        [JsonIgnore]
        public virtual Boolean DevOnly { get; }

        [JsonIgnore]
        public virtual Boolean Blockable { get; }

        [JsonIgnore]
        public virtual Boolean InGroupOnly { get; }

        [JsonIgnore]
        public virtual Boolean LangAdminOnly { get; }

        [JsonIgnore]
        public virtual Boolean AllowAnonymousAdmins { get; }
    }

    /// <summary>
    /// Command or function call triggered by a user in the game platform, that needs to be forwarded to a game node
    /// </summary>
    public abstract class NodeCommand<TNodeCallback> : GameCommand
        where TNodeCallback : NodeCallback
    {
        public virtual TNodeCallback GetCallback()
        {
            var callback = Activator.CreateInstance<TNodeCallback>();

            callback.User = UserInfo.Create(this.User);
            callback.Channel = ChannelInfo.Create(this.Channel);
            callback.SetSource(this.Source);

            return callback;
        }
    }
}
