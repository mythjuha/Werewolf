using Shared.Interfaces;

namespace DevPlayerPlatform
{
    public class InteractionCallbackSource: ICallbackSource
    {
        public String? Token { get; set; }

        public InteractionCallbackSource() { }

        public InteractionCallbackSource(String token)
        {
            this.Token = token;
        }
    }
}
