using Werewolf.Interfaces;
using System;
using System.Text.Json.Serialization;

namespace Werewolf.Commands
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
    public abstract class ActionResponse<TRequest, TMessage> : NodeCommand<TMessage>, IActionResponse
        where TRequest : ActionRequest 
        where TMessage : NodeActionResponseMessage<TRequest>
    {
        public String Value { get; set; }

        [JsonIgnore]
        public Type RequestType => typeof(TRequest);

        public override TMessage GetMessage()
        {
            var message = base.GetMessage();
            message.Value = this.Value;

            return message;
        }
    }
}