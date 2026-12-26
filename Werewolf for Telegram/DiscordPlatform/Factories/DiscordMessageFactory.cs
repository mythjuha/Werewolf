using Werewolf.Discord.Model;
using Werewolf.Enumerations;
using Werewolf.Interfaces;

namespace Werewolf.Discord.Factories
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
