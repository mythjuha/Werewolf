using Werewolf.Discord.Model;
using Microsoft.Extensions.DependencyInjection;
using Werewolf.Interfaces;

namespace Werewolf.Discord.Factories
{
    public class DiscordChannelFactory : IChannelFactory<DiscordChannel>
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

        public DiscordChannelFactory(IServiceProvider serviceProvider)
        {
            this.ServiceProvider = serviceProvider;
        }

        public IChannel GetChannel(Int64 channelId, String? name)
        {
            return new DiscordChannel(this.Platform, channelId, name);
        }

        public IChannel GetChannel(NetCord.Channel channel)
        {
            return new DiscordChannel(this.Platform, channel);
        }
    }
}
