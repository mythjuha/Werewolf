using Werewolf.Commands;
using System;
using System.Text.Json.Serialization;

namespace Werewolf.Interfaces
{
    public interface IChannel: IEquatable<IChannel>, IEquatable<ChannelInfo>
    {
        public Int64 Id { get; }
        public String Name { get; }

        [JsonIgnore]
        public IGamePlatform Platform { get; }
    }
}
