using Werewolf.Enumerations;
using Werewolf.Interfaces;
using System.Diagnostics.CodeAnalysis;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Werewolf.Telegram
{
    public class TelegramMessage : GameMessage
    {
        public InlineKeyboardMarkup? ReplyMarkup { get; set; }
        public String? Caption { get; init; }
        public InputFile? Document { get; init; }

        public Int32? ReplyToMessageId { get; init; }
        public Boolean DisableWebPagePreview { get; init; } = true;
        public Boolean DisableNotify { get; init; }

        [SetsRequiredMembers]
        public TelegramMessage(String text) :
            base(text)
        {
        }

        [SetsRequiredMembers]
        public TelegramMessage(String text, TextMode mode) :
            base(text, mode)
        {
        }
    }
}
