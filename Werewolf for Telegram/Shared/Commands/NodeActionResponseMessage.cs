using Microsoft.Extensions.DependencyInjection;
using Werewolf.Interfaces;
using System;
using System.Text.Json.Serialization;

namespace Werewolf.Commands
{
    public abstract class NodeActionResponseMessage<TRequest> : NodeCommandMessage where TRequest : ActionRequest
    {
        [JsonIgnore]
        public Type RequestType => typeof(TRequest);
        public String Value { get; set; }
    }

    /// <summary>
    /// Adds a typed conversion from an action response message to its corresponding response object.
    /// </summary>
    public abstract class NodeActionResponseMessage<TRequest, TResponse> : NodeActionResponseMessage<TRequest>
        where TRequest : ActionRequest
        where TResponse : GameCommand, IActionResponse, new()
    {
        public TResponse ToResponse(IServiceProvider serviceProvider, IUser defaultUser = null, IChannel defaultChannel = null)
        {
            var user = this.User == null
                ? defaultUser
                : defaultUser != null && defaultUser.Equals(this.User)
                    ? defaultUser
                    : serviceProvider.GetRequiredKeyedService<IGamePlatform>(this.User.PlatformName)
                        .UserFactory.GetUser(this.User.PlatformId, this.User.Name);

            if (user == null)
                throw new InvalidOperationException("The message does not contain a user and no default user was provided.");

            var channel = this.Channel == null
                ? defaultChannel
                : serviceProvider.GetRequiredKeyedService<IGamePlatform>(this.Channel.PlatformName)
                    .ChannelFactory.GetChannel(this.Channel.PlatformId, this.Channel.Name);
            var platform = user.Platform;

            var response = this.CreateResponse();
            response.Platform = platform;
            response.User = user;
            response.Channel = channel;
            response.Source = platform.CallbackSourceFactory.DeserializeSource(this.Source);
            response.Value = this.Value;

            return response;
        }

        protected abstract TResponse CreateResponse();
    }

    public abstract class ActionResponseMessage<TRequest, TResponse> : NodeActionResponseMessage<TRequest, TResponse>
        where TRequest : ActionRequest
        where TResponse : GameCommand, IActionResponse, new()
    {
        protected override TResponse CreateResponse() => new();
    }
}