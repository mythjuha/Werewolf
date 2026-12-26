using Microsoft.Extensions.DependencyInjection;
using Werewolf.Interfaces;

namespace Werewolf.Telegram.Factories
{
    public class TelegramUserFactory : IUserFactory<TelegramUser>
    {
        private IServiceProvider ServiceProvider { get; }

        public TelegramUserFactory(IServiceProvider serviceProvider)
        {
            this.ServiceProvider = serviceProvider;
        }

        public IUser GetUser(Int64 userId, String name)
        {
            return new TelegramUser(this.ServiceProvider.GetRequiredService<Platform>(), userId, name);
        }
    }
}
