using Werewolf.Enumerations;
using Telegram.Bot.Types.Enums;

namespace Werewolf.Telegram.Extensions
{
    internal static class EnumExtensions
    {
        public static ParseMode ToParseMode(this TextMode textMode)
        {
            return textMode switch
            {
                TextMode.PlainText => ParseMode.None,
                TextMode.Markdown => ParseMode.Markdown,
                TextMode.Html => ParseMode.Html,
                _ => throw new ArgumentOutOfRangeException(nameof(textMode), textMode, null)
            };
        }
    }
}
