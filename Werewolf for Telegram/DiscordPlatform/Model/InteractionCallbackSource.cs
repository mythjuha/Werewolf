using Shared.Interfaces;

namespace DiscordPlatform.Model
{
    public class InteractionCallbackSource: ICallbackSource
    {
        public UInt64? ApplicationId { get; set; }
        public String? Token { get; set; }

        public InteractionCallbackSource() { }

        public InteractionCallbackSource(UInt64 applicationId, String token)
        {
            this.ApplicationId = applicationId;
            this.Token = token;
        }
    }
}
