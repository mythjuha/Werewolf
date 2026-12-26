using Microsoft.Extensions.DependencyInjection;
using Werewolf.Interfaces;

namespace Werewolf.Bot.Platform.Factories
{
    public class BotUserFactory : IUserFactory<BotUser>
    {
        private IServiceProvider ServiceProvider { get; }

        public BotUserFactory(IServiceProvider serviceProvider)
        {
            this.ServiceProvider = serviceProvider;
        }

        public IUser GetUser(Int64 userId, String username)
        {
            return new BotUser(this.ServiceProvider.GetRequiredService<Platform>(), userId, username);
        }
    }
}
