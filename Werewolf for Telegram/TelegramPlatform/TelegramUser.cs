using Shared.Interfaces;
using Telegram.Bot.Types;

namespace TelegramPlatform
{
    internal class TelegramUser: IUser
    {
        private User User { get; }

        public Int64 Id => this.User.Id;
        public String Username => this.User.Username ?? $"{this.User.FirstName} {this.User.LastName}".Trim();

        public TelegramUser(User user)
        {
            User = user;
        }
    }
}
