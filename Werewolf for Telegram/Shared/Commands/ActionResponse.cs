using Shared.Interfaces;
using System;

namespace Shared.Commands
{
    /// <summary>
    /// Represents a response to a <see cref="ActionRequest">Action Request</see>
    /// </summary>
    public interface IActionResponse
    {
        public String Value { get; set; }
    }

    /// <summary>
    /// Represents a response to a game <see cref="ActionRequest">Action Request</see> that needs to be forwarded to a game node
    /// </summary>
    public abstract class ActionResponse<TRequest, TCallback> : NodeCommand<TCallback>, IActionResponse
        where TRequest : ActionRequest 
        where TCallback : NodeActionCallback<TRequest>
    {
        public String Value { get; set; }

        public override TCallback GetCallback()
        {
            var callback = Activator.CreateInstance<TCallback>();

            callback.User = UserInfo.Create(this.User);
            callback.Channel = ChannelInfo.Create(this.Channel);
            callback.SetSource(this.Source);
            callback.Value = this.Value;

            return callback;
        }
    }
}