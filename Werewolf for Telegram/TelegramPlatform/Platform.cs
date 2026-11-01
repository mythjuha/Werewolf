using Shared;
using Shared.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Requests;
using TelegramPlatform.Extensions;

namespace TelegramPlatform
{
    public class Platform : IGamePlatform<TelegramChannel, TelegramMessage, TelegramUser>
    {
        internal static Int64 ErrorChannelId = -1001098399855;
        internal static Int64 DebugChannelId = -1001077134233;

        private TelegramBotClient TelegramBot { get; }
        public IChannel ErrorChannel { get; }
        public IChannel DebugChannel { get; }

        public Int32 MessagesSent { get; private set; }

        public Platform(String apiToken)
        {
            this.TelegramBot = new TelegramBotClient(apiToken);
            this.TelegramBot.OnMakingApiRequest += Bot_OnMakingApiRequest;

            this.ErrorChannel = new TelegramChannel(ErrorChannelId);
            this.DebugChannel = new TelegramChannel(DebugChannelId);
        }

        public async Task<IUser> GetCurrentUser()
        {
            var user = await this.TelegramBot.SendRequest(new GetMeRequest(), default);
            return new TelegramUser(user);
        }

        public IMessage SendMessageToChannel(IChannel channel, IMessage message)
        {
            if (!(channel is TelegramChannel telegramChannel))
            {
                throw new ArgumentException("Channel must be a TelegramChannel", nameof(channel));
            }

            return this.SendMessageToChannel(telegramChannel, message);
        }

        internal IMessage SendMessageToChannel(TelegramChannel channel, IMessage message)
        {
            Telegram.Bot.Types.Message response;

            if (message is TelegramMessage telegramMessage)
            {
                if (telegramMessage.Document != null)
                {
                    response = this.TelegramBot.SendDocument(chatId: channel.ChannelId, document: telegramMessage.Document, caption: telegramMessage.Caption, parseMode: telegramMessage.Mode.ToParseMode(), replyMarkup: telegramMessage.ReplyMarkup).Result;
                }
                else
                {
                    response = this.TelegramBot.SendTextMessageAsync(chatId: channel.ChannelId, text: telegramMessage.Text, parseMode: telegramMessage.Mode.ToParseMode(), replyMarkup: telegramMessage.ReplyMarkup).Result;
                }
            }
            else
            {
                response = this.TelegramBot.SendTextMessageAsync(chatId: channel.ChannelId, text: message.Text, parseMode: message.Mode.ToParseMode()).Result;
            }

            message.Id = response.MessageId;

            return message;
        }

        public IMessage SendMessageToUser(IUser user, IMessage message)
        {
            if (!(user is TelegramUser telegramUser))
            {
                throw new ArgumentException("User must be a TelegramUser", nameof(user));
            }

            return this.SendMessageToUser(telegramUser, message);
        }

        internal IMessage SendMessageToUser(TelegramUser user, IMessage message)
        {
            throw new NotImplementedException();
        }
        
        public IMessage ModifyMessage(IChannel channel, IMessage message)
        {
            if (!(channel is TelegramChannel telegramChannel))
            {
                throw new ArgumentException("Channel must be a TelegramChannel", nameof(channel));
            }

            return this.ModifyMessage(telegramChannel, message);
        }

        internal IMessage ModifyMessage(TelegramChannel channel, IMessage message)
        {
            if (message?.Id == null)
                throw new ArgumentException("Message must have an Id to be modified", nameof(message));

            Telegram.Bot.Types.Message response;

            if (message is TelegramMessage telegramMessage)
            {
                this.TelegramBot.SendRequest(new EditMessageTextRequest
                {
                    ChatId = channel.ChannelId,
                    MessageId = telegramMessage.Id.Value,
                    Text = telegramMessage.Text,
                    ParseMode = telegramMessage.Mode.ToParseMode(),
                    ReplyMarkup = telegramMessage.ReplyMarkup
                }).Wait();
            }
            else
            {
                this.TelegramBot.SendRequest(new EditMessageTextRequest
                {
                    ChatId = channel.ChannelId,
                    MessageId = message.Id.Value,
                    Text = message.Text,
                    ParseMode = message.Mode.ToParseMode()
                }).Wait();
            }

            return message;
        }

        public void DeleteMessageFromChannel(IChannel channel, IMessage message)
        {
            if (!(channel is TelegramChannel telegramChannel))
            {
                throw new ArgumentException("Channel must be a TelegramChannel", nameof(channel));
            }

            if (!(message is TelegramMessage telegramMessage))
            {
                throw new ArgumentException("Message must be a TelegramMessage", nameof(message));
            }

            this.DeleteMessageFromChannel(telegramChannel, telegramMessage);
        }

        internal void DeleteMessageFromChannel(TelegramChannel channel, TelegramMessage message)
        {
            this.TelegramBot.SendRequest(new DeleteMessageRequest { ChatId = channel.ChannelId, MessageId = message.MessageId });
        }

        public Int32 GetChannelMemberCount(IChannel channel)
        {
            if (!(channel is TelegramChannel telegramChannel))
            {
                throw new ArgumentException("Channel must be a TelegramChannel", nameof(channel));
            }

            return this.GetChannelMemberCount(telegramChannel);
        }

        internal Int32 GetChannelMemberCount(TelegramChannel channel)
        {
            var memberCount = this.TelegramBot.SendRequest(new GetChatMemberCountRequest { ChatId = channel.ChannelId }).Result;
            return memberCount;
        }

        private ValueTask Bot_OnMakingApiRequest(ITelegramBotClient botClient, Telegram.Bot.Args.ApiRequestEventArgs args, CancellationToken cancellationToken = default(CancellationToken))
        {
            var method = args.Request.MethodName.ToLower();

            if (method.StartsWith("send") || method.StartsWith("edit"))
            {
                this.MessagesSent++;
            }

            return new ValueTask();
        }
    }
}
