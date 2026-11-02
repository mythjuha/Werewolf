using Shared.Enumerations;
using Shared.Interfaces;

namespace TelegramPlatform.Factories
{
    public class TelegramMessageFactory : IMessageFactory<TelegramMessage>
    {
        public IMessage CreateMessage(String text)
        {
            return new TelegramMessage(text);
        }

        public IMessage CreateMessage(String text, TextMode textMode)
        {
            return new TelegramMessage(text, textMode);
        }

        public IMessage GetMessage(Int64 messageId)
        {
            throw new NotImplementedException();
        }
    }
}
