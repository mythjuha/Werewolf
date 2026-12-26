using Werewolf.Interfaces;

namespace Werewolf.Discord.Model
{
    public class InteractionModifyMessageSource : ICallbackSource
    {
        public UInt64? ApplicationId { get; set; }
        public String? Token { get; set; }
        public UInt64? ChannelId { get; set; }
        public UInt64? MessageId { get; set; }

        public InteractionModifyMessageSource()
        {
        }

        public InteractionModifyMessageSource(UInt64 applicationId, String token, UInt64 channelId, UInt64 messageId)
        {
            this.ApplicationId = applicationId;
            this.Token = token;
            this.ChannelId = channelId;
            this.MessageId = messageId;
        }
    }
}
