using Shared.Interfaces;

namespace TelegramPlatform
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
