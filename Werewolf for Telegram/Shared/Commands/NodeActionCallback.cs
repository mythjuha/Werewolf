using System;
using System.Text.Json.Serialization;

namespace Shared.Commands
{
    public abstract class NodeActionCallback<TRequest> : NodeCallback where TRequest : ActionRequest
    {
        [JsonIgnore]
        public Type RequestType => typeof(TRequest);
        public String Value { get; set; }
    }
}