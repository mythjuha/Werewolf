using Werewolf.Discord.Model;
using Microsoft.Extensions.DependencyInjection;
using Werewolf.Interfaces;

namespace Werewolf.Discord.Factories
{
    public class DiscordUserFactory : IUserFactory<DiscordUser>
    {
        private Platform? _platform;

        public IServiceProvider ServiceProvider { get; }
        public Platform Platform
        {
            get
            {
                if (this._platform == null)
                    this._platform = this.ServiceProvider.GetRequiredService<Platform>();

                return _platform;
            }
        }

        public DiscordUserFactory(IServiceProvider serviceProvider)
        {
            this.ServiceProvider = serviceProvider;
        }

        public IUser GetUser(Int64 userId, String username)
        {
            return new DiscordUser(this.Platform, userId, username);
        }

        public IUser GetUser(NetCord.User user)
        {
            return new DiscordUser(this.Platform, user);
        }
    }
}
