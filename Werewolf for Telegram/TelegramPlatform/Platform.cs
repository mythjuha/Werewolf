using Werewolf.Extensions;
using Werewolf.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Args;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;
using Werewolf.Telegram.Extensions;
using Werewolf.Telegram.Factories;

namespace Werewolf.Telegram
{
    public class Platform : GamePlatform<TelegramChannel, TelegramMessage, TelegramUser, InteractionCallbackSource>
    {
        public static String Name => "Telegram";
        public override String PlatformName => Platform.Name;

        internal static Int64 ErrorChannelId = -1001098399855;
        internal static Int64 DebugChannelId = -1001077134233;

        private TelegramBotClient TelegramBot { get; }

        public override IChannelFactory ChannelFactory { get; }
        public override IMessageFactory MessageFactory { get; }
        public override IUserFactory UserFactory { get; }
        public override ICallbackSourceFactory CallbackSourceFactory { get; }

        public override IChannel ErrorChannel { get; }
        public override IChannel DebugChannel { get; }

        public Platform(TelegramSettings settings, TelegramChannelFactory channelFactory, TelegramMessageFactory messageFactory, TelegramUserFactory userFactory, InteractionCallbackSourceFactory callbackSourceFactory)
        {
            this.ChannelFactory = channelFactory;
            this.MessageFactory = messageFactory;
            this.UserFactory = userFactory;
            this.CallbackSourceFactory = callbackSourceFactory;

            this.TelegramBot = new TelegramBotClient(settings.ApiToken);
            this.TelegramBot.OnMakingApiRequest += Bot_OnMakingApiRequest;

            this.ErrorChannel = this.ChannelFactory.GetChannel(ErrorChannelId, "Error Channel");
            this.DebugChannel = this.ChannelFactory.GetChannel(DebugChannelId, "Debug Channel");
        }

        public override String GetUserHandle(IUser user)
        {
            return $"<a href=\"tg://user?id={user.PlatformId}\">{user.Name.FormatHTML()}</a>";
        }

        public override async Task<IUser> GetBotInformation()
        {
            var user = await this.TelegramBot.SendRequest(new GetMeRequest(), default);
            return new TelegramUser(this, user);
        }

        protected override async Task<IMessage> SendMessageToChannel(TelegramChannel channel, IMessage message)
        {
            Message response;

            if (message is TelegramMessage telegramMessage)
            {
                if (telegramMessage.Document != null)
                {
                    response = await this.TelegramBot.SendDocument(chatId: channel.Id, document: telegramMessage.Document, caption: telegramMessage.Caption, parseMode: telegramMessage.Mode.ToParseMode(), replyMarkup: telegramMessage.ReplyMarkup);
                }
                else
                {
                    response = await this.TelegramBot.SendTextMessageAsync(chatId: channel.Id, text: telegramMessage.Text, parseMode: telegramMessage.Mode.ToParseMode(), replyMarkup: telegramMessage.ReplyMarkup);
                }
            }
            else
            {
                response = await this.TelegramBot.SendTextMessageAsync(chatId: channel.Id, text: message.Text, parseMode: message.Mode.ToParseMode());
            }

            message.Id = response.MessageId;

            return message;
        }

        protected override async Task<IMessage> SendMessageToUser(TelegramUser user, IMessage message)
        {
            throw new NotImplementedException();
        }

        protected override async Task<IMessage> ModifyMessage(TelegramChannel channel, TelegramMessage message)
        {
            if (message?.Id == null)
                throw new ArgumentException("Message must have an Id to be modified", nameof(message));

            await this.TelegramBot.SendRequest(new EditMessageTextRequest
            {
                ChatId = channel.Id,
                MessageId = Convert.ToInt32(message.Id.Value),
                Text = message.Text,
                ParseMode = message.Mode.ToParseMode(),
                ReplyMarkup = message.ReplyMarkup
            });

            return message;
        }

        protected override async Task<IMessage> ModifyPlayerMessage(TelegramUser user, TelegramMessage message)
        {
            if (message?.Id == null)
                throw new ArgumentException("Message must have an Id to be modified", nameof(message));

            await this.TelegramBot.SendRequest(new EditMessageTextRequest
            {
                ChatId = user.PlatformId,
                MessageId = Convert.ToInt32(message.Id.Value),
                Text = message.Text,
                ParseMode = message.Mode.ToParseMode(),
                ReplyMarkup = message.ReplyMarkup
            });

            return message;
        }

        protected override async Task DeleteMessageFromChannel(TelegramChannel channel, TelegramMessage message)
        {
            if (message.Id == null)
                return;

            await this.TelegramBot.SendRequest(new DeleteMessageRequest { ChatId = channel.Id, MessageId = Convert.ToInt32(message.Id.Value) });
        }

        protected override async Task<Int32> GetChannelMemberCount(TelegramChannel channel)
        {
            var memberCount = await this.TelegramBot.SendRequest(new GetChatMemberCountRequest { ChatId = channel.Id });
            return memberCount;
        }

        protected override async Task LeaveChannel(TelegramChannel channel)
        {
            await this.TelegramBot.LeaveChat(channel.Id);
        }

        private ValueTask Bot_OnMakingApiRequest(ITelegramBotClient botClient, ApiRequestEventArgs args, CancellationToken cancellationToken = default(CancellationToken))
        {
            var method = args.Request.MethodName.ToLower();

            if (method.StartsWith("send") || method.StartsWith("edit"))
            {
                this.MessagesSent++;
            }

            return new ValueTask();
        }

        public override Task<Boolean> IsUserChannelAdministrator(TelegramUser user, TelegramChannel channel)
        {
            throw new NotImplementedException();
        }
    }
}
