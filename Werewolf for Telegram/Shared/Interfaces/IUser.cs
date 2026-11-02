using Shared.Commands;
using System;
using System.Text.Json.Serialization;

namespace Shared.Interfaces
{
    public interface IUser: IEquatable<IUser>, IEquatable<UserInfo>
    {
        public String Name { get; }
        public String PlatformName { get; }
        public Int64 PlatformId { get; }

        [JsonIgnore]
        public IGamePlatform Platform { get; }
    }
}
