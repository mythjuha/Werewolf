using Werewolf.Interfaces;

namespace Werewolf.Telegram
{
    public class InteractionCallbackSource: ICallbackSource
    {
        String? Token { get; set; }

        public InteractionCallbackSource() { }

        public InteractionCallbackSource(String token)
        {
            this.Token = token;
        }
    }
}
