using DiscordPlatform.Model;
using Shared.Enumerations;
using Shared.Interfaces;

namespace DiscordPlatform.Factories
{
    public class DiscordMessageFactory : IMessageFactory<DiscordMessage>
    {
        public IMessage CreateMessage(String text)
        {
            return new DiscordMessage(text);
        }

        public IMessage CreateMessage(String text, TextMode textMode)
        {
            return new DiscordMessage(text, textMode);
        }

        public IMessage GetMessage(Int64 messageId)
        {
            throw new NotImplementedException();
        }
    }
}
