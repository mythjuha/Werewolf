using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Werewolf_Node.Helpers;

internal static class TelegramBotClientExtensions
{
    public static Task<User> GetMeAsync(this TelegramBotClient bot, CancellationToken cancellationToken = default) =>
        bot.SendRequest(new GetMeRequest(), cancellationToken);

    public static Task<Message> SendTextMessageAsync(this TelegramBotClient bot, ChatId chatId, string text,
        ReplyMarkup? replyMarkup = null, ParseMode? parseMode = null,
        bool disableWebPagePreview = false, bool disableNotification = false,
        int? replyToMessageId = null, CancellationToken cancellationToken = default)
    {
        var request = new SendMessageRequest
        {
            ChatId = chatId,
            Text = text,
            ReplyMarkup = replyMarkup,
            LinkPreviewOptions = new LinkPreviewOptions { IsDisabled = disableWebPagePreview },
            DisableNotification = disableNotification,
            ReplyParameters = replyToMessageId.HasValue
                ? new ReplyParameters { MessageId = replyToMessageId.Value }
                : null
        };
        if (parseMode.HasValue) request.ParseMode = parseMode.Value;
        return bot.SendRequest(request, cancellationToken);
    }

    public static Task<Message> EditMessageTextAsync(this TelegramBotClient bot, ChatId chatId, int messageId,
        string text, ParseMode? parseMode = null, bool disableWebPagePreview = false,
        InlineKeyboardMarkup? replyMarkup = null, CancellationToken cancellationToken = default)
    {
        var request = new EditMessageTextRequest
        {
            ChatId = chatId,
            MessageId = messageId,
            Text = text,
            LinkPreviewOptions = new LinkPreviewOptions { IsDisabled = disableWebPagePreview },
            ReplyMarkup = replyMarkup
        };
        if (parseMode.HasValue) request.ParseMode = parseMode.Value;
        return bot.SendRequest(request, cancellationToken);
    }
}
