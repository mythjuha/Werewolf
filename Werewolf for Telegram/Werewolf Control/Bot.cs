using Werewolf.Database;
using Microsoft.Extensions.DependencyInjection;
using Werewolf;
using Werewolf.Commands;
using Werewolf.Commands.GameCommands;
using Werewolf.Helpers;
using Werewolf.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TcpData;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
using Werewolf.Control.Helpers;
using Werewolf.Control.Models;
using Update = Telegram.Bot.Types.Update;

namespace Werewolf.Control
{
    internal partial class Bot
    {
        public IServiceProvider ServiceProvider { get; }
        public IEnumerable<IGamePlatform> Platforms { get; }
        public Control Control { get; }

        public HashSet<Node> Nodes = new HashSet<Node>();
        public DateTime StartTime = DateTime.UtcNow;
        public bool Running = true;
        public long CommandsReceived = 0;
        public long MessagesProcessed = 0;
        public long MessagesReceived = 0;
        public long TotalPlayers = 0;
        public long TotalGames = 0;
        public int MessagesSent = 0;
        public string CurrentStatus = "";
        //internal string RootDirectory
        //{
        //    get
        //    {
        //        return Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
        //    }
        //}
        internal string LogDirectory => Path.Combine(DirectoryHelper.RootDirectory, "..", "Logs");
        internal delegate void ChatCommandMethod(Update u, string[] args);
        internal List<Command> Commands = [];
        
        public Bot(IServiceProvider serviceProvider, Control control, IEnumerable<IGamePlatform> platforms)
        {
            this.ServiceProvider = serviceProvider;
            this.Control = control;
            this.Platforms = platforms;
        }

        public async Task Initialize(string updateid = null)
        {
            this.StartTime = DateTime.UtcNow;

            /*
            //load the commands list
            foreach (var m in typeof(Commands).GetMethods())
            {
                var c = new Command();

                foreach (var a in m.GetCustomAttributes(true))
                {
                    if (a is Attributes.Command)
                    {
                        var ca = a as Attributes.Command;
                        c.Blockable = ca.Blockable;
                        c.DevOnly = ca.DevOnly;
                        c.GlobalAdminOnly = ca.GlobalAdminOnly;
                        c.GroupAdminOnly = ca.GroupAdminOnly;
                        c.Trigger = ca.Trigger;
                        c.Method = (ChatCommandMethod)Delegate.CreateDelegate(typeof(ChatCommandMethod), m);
                        c.InGroupOnly = ca.InGroupOnly;
                        c.LangAdminOnly = ca.LangAdminOnly;
                        c.AllowAnonymousAdmins = ca.AllowAnonymousAdmins;
                        Commands.Add(c);
                    }
                }
            }
            */

            ReceiverOptions receiverOptions = new ReceiverOptions() { AllowedUpdates = new[] { UpdateType.Message, UpdateType.MyChatMember, UpdateType.InlineQuery, UpdateType.ChosenInlineResult, UpdateType.CallbackQuery, UpdateType.PreCheckoutQuery }, Limit = 100 };
            
            var cts = new CancellationTokenSource();

            if (!String.IsNullOrEmpty(updateid))
            {
                foreach (var p in Platforms)
                {
                    await p.SendMessageToChannel(p.DebugChannel, new GameMessage($"Control updated\n{Control.GetVersion()}"));
                }
            }


            //now we can start receiving
            //Api.ReceiveAsync(options: receiverOptions, cancellationToken: cts.Token);
            //Api.OnMakingApiRequest += Api_OnMakingApiRequest;
        }

        //TODO this needs to be an event
        public void NodeConnected(Node n)
        {
#if DEBUG
            //Api.SendTextMessageAsync(Settings.MainChatId, $"Node connected with guid {n.ClientId}");
#endif
        }

        /*
        //private static ValueTask Api_OnMakingApiRequest(ITelegramBotClient botClient, ApiRequestEventArgs args, CancellationToken cancellationToken = default(CancellationToken))
        //{
        //    var method = args.Request.MethodName.ToLower();

        //    if (method.StartsWith("getUpdate"))
        //    {
        //        Control.Log.Info("Getting updates");
        //    }

        //    if (method.StartsWith("send") || method.StartsWith("edit"))
        //    {
        //        MessagesSent++;
        //    }

        //    return new ValueTask();
        //}

        private readonly Update[] EmptyUpdates = { };
        public int MessageOffset { get; set; }
        public bool IsReceiving { get; set; }

        private CancellationTokenSource _receivingCancellationTokenSource;
#pragma warning disable AsyncFixer03 // Avoid fire & forget async void methods
        private async void ReceiveAsync(this ITelegramBotClient client,
            ReceiverOptions options,
            CancellationToken cancellationToken)
        {
            var sw = new Stopwatch();
            IsReceiving = true;
            while (!cancellationToken.IsCancellationRequested)
            {
                var timeout = 30;
                var updates = EmptyUpdates;
                sw.Reset();
                try
                {
                    //let's see if Telegram is responding slowly....
                    Control.Log.Info("Starting a getUpdates request");
                    sw.Start();
                    updates = await client.SendRequest(new GetUpdatesRequest
                    {
                        Offset = MessageOffset,
                        Timeout = timeout,
                        Limit = options.Limit,
                        AllowedUpdates = options.AllowedUpdates
                    }, cancellationToken).ConfigureAwait(false);
                    sw.Stop();
                    Control.Log.Info($"Time to receive updates: {sw.ElapsedMilliseconds}ms");
                }
                catch (OperationCanceledException opException)
                {
                    Control.Log.Error("Error getting updates", opException);
                }
                catch (ApiRequestException apiException)
                {
                    Control.Log.Error("Error getting updates", apiException);
                    OnReceiveError?.Invoke("receiver", apiException);
                }
                catch (Exception generalException)
                {
                    Control.Log.Error("Error getting updates", generalException);
                    OnReceiveGeneralError?.Invoke("receiver", generalException);
                }

                try
                {
                    Control.Log.Info($"Received {updates.Length} updates, processing");
                    MessagesReceived += updates.Length;
                    new Task(() =>
                    {
                        foreach (var update in updates)
                        {
                            OnUpdateReceived(new UpdateEventArgs(update));
                        }
                    }).Start();
                    if (updates.Length > 0)
                        MessageOffset = updates[updates.Length - 1].Id + 1;
                }
                catch (Exception e)
                {
                    Control.Log.Error("Error getting updates", e);
                    IsReceiving = false;
                    throw;
                }
            }

            IsReceiving = false;
        }

        #region Events

        /// <summary>
        /// Occurs before sending a request to API
        /// </summary>
        public event EventHandler<ApiRequestEventArgs> MakingApiRequest;

        /// <summary>
        /// Occurs after receiving the response to an API request
        /// </summary>
        public event EventHandler<ApiResponseEventArgs> ApiResponseReceived;

        /// <summary>
        /// Raises the <see cref="OnUpdate" />, <see cref="OnMessage"/>, <see cref="OnInlineQuery"/>, <see cref="OnInlineResultChosen"/> and <see cref="OnCallbackQuery"/> events.
        /// </summary>
        /// <param name="e">The <see cref="UpdateEventArgs"/> instance containing the event data.</param>
        static void OnUpdateReceived(UpdateEventArgs e)
        {
            if (e.Update.EditedMessage != null) return;
            if (e.Update.Message?.ViaBot != null && e.Update.Message.Chat.Type != ChatType.Private) return;
            if (e.Update.Message?.Document != null && e.Update.Message.Chat.Type != ChatType.Private) return;
            if (e.Update.Message?.Animation != null && e.Update.Message.Chat.Type != ChatType.Private) return;
            if (e.Update.Message?.Audio != null) return;
            if (e.Update.Message?.Caption != null && e.Update.Message.Chat.Type != ChatType.Private) return;
            if (e.Update.Message?.Location != null) return;
            if (e.Update.Message?.Game != null) return;
            if (e.Update.Message?.Photo != null) return;
            if (e.Update.Message?.Sticker != null) return;
            if (e.Update.Message?.Video != null) return;
            if (e.Update.Message?.Voice != null) return;
            //Program.log.Info(JsonSerializer.Serialize(e.Update));
            //OnUpdate?.Invoke("receiver", e);

            switch (e.Update.Type)
            {
                case UpdateType.Message:

                    //OnMessage?.Invoke("receiver", e);
                    UpdateHandler.UpdateReceived(Api, e.Update);
                    break;

                case UpdateType.InlineQuery:
                    //OnInlineQuery?.Invoke("receiver", e);
                    UpdateHandler.InlineQueryReceived(Api, e.Update.InlineQuery);
                    break;

                case UpdateType.ChosenInlineResult:
                    //OnInlineResultChosen?.Invoke("receiver", e);
                    break;

                case UpdateType.CallbackQuery:
                    //OnCallbackQuery?.Invoke("receiver", e);
                    UpdateHandler.CallbackReceived(Api, e.Update.CallbackQuery);
                    break;

                case UpdateType.EditedMessage:
                    //OnMessageEdited?.Invoke("receiver", e);
                    break;

                case UpdateType.PreCheckoutQuery:
                    UpdateHandler.PreCheckoutReceived(Api, e.Update.PreCheckoutQuery);
                    break;
            }
        }

        /// <summary>
        /// Occurs when an <see cref="Update"/> is received.
        /// </summary>
        public event EventHandler<UpdateEventArgs> OnUpdate;

        /// <summary>
        /// Occurs when a <see cref="Message"/> is received.
        /// </summary>
        public event EventHandler<MessageEventArgs> OnMessage;

        /// <summary>
        /// Occurs when <see cref="Message"/> was edited.
        /// </summary>
        public event EventHandler<MessageEventArgs> OnMessageEdited;

        /// <summary>
        /// Occurs when an <see cref="InlineQuery"/> is received.
        /// </summary>
        public event EventHandler<InlineQueryEventArgs> OnInlineQuery;

        /// <summary>
        /// Occurs when a <see cref="ChosenInlineResult"/> is received.
        /// </summary>
        public event EventHandler<ChosenInlineResultEventArgs> OnInlineResultChosen;

        /// <summary>
        /// Occurs when an <see cref="CallbackQuery"/> is received
        /// </summary>
        public event EventHandler<CallbackQueryEventArgs> OnCallbackQuery;

        /// <summary>
        /// Occurs when an error occurs during the background update pooling.
        /// </summary>
        public event EventHandler<ReceiveErrorEventArgs> OnReceiveError;

        /// <summary>
        /// Occurs when an error occurs during the background update pooling.
        /// </summary>
        public event EventHandler<ReceiveGeneralErrorEventArgs> OnReceiveGeneralError;

        #endregion

        private async Task Receive()
        {
            while (true)
            {

            }
        }

        internal void ReplyToCallback(CallbackQuery query, string text = null, bool edit = true, bool showAlert = false, InlineKeyboardMarkup replyMarkup = null, ParseMode parsemode = ParseMode.Html, bool disableWebPagePreview = false)
        {
            //first answer the callback
            Bot.Api.AnswerCallbackQueryAsync(callbackQueryId: query.Id, text: edit ? null : text, showAlert: showAlert);
            //edit the original message
            if (edit)
                Edit(query, text, replyMarkup, parsemode, disableWebPagePreview);
        }

        internal Task<Message> Edit(CallbackQuery query, string text, InlineKeyboardMarkup replyMarkup = null, ParseMode parsemode = ParseMode.Html, bool disableWebPagePreview = false)
        {
            return Edit(query.Message.Chat.Id, query.Message.MessageId, text, replyMarkup, parsemode, disableWebPagePreview);
        }

        internal Task<Message> Edit(long id, int msgId, string text, InlineKeyboardMarkup replyMarkup = null, ParseMode parsemode = ParseMode.Html, bool disableWebPagePreview = false)
        {
            return Bot.Api.EditMessageTextAsync(chatId: id, messageId: msgId, text: text, parseMode: parsemode, disableWebPagePreview: disableWebPagePreview, replyMarkup: replyMarkup);
        }

     
        private Task ApiOnReceiveError(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            //if (!Api.IsReceiving)
            //{
            //    Api.StartReceiving();
            //}
            var e = exception;
            using (var sw = new StreamWriter(Path.Combine(RootDirectory, "..", "Logs", "apireceiveerror.log"), true))
            {
                sw.WriteLine($"{DateTime.UtcNow} - {e.Message}\n{e.Source}");
            }

            return Task.CompletedTask;

        }

        private void Reboot()
        {
            Running = false;
            Control.Running = false;
            Process.Start(StaticBot.GetRestartStartInfo());
            Environment.Exit(4);

        }




        //TODO this needs to be an event as well
        public void Disconnect(this Node n, bool notify = true)
        {
#if DEBUG
            //Api.SendTextMessageAsync(Settings.MainChatId, $"Node disconnected with guid {n.ClientId}");
#endif
            if (notify && n.Games.Count > 2)
            {
                foreach (var g in n.Games)
                {
                    SendMessageToChannel(UpdateHandler.GetLocaleString("NodeShutsDown", g.Language), g.GroupId);
                }
            }

            Nodes.Remove(n);
            n = null;
        }


        internal Task<Message> SendMessageToChannel(string message, long id, bool clearKeyboard = false, InlineKeyboardMarkup customMenu = null, ParseMode parseMode = ParseMode.Html, int? messageThreadId = null)
        {
            //MessagesSent++;
            //message = message.Replace("`",@"\`");
            if (clearKeyboard)
            {
                //var menu = new ReplyKeyboardRemove() { RemoveKeyboard = true };
                return Api.SendTextMessageAsync(chatId: id, text: message, replyMarkup: customMenu, disableWebPagePreview: true, parseMode: parseMode, messageThreadId: messageThreadId);
            }
            else if (customMenu != null)
            {
                return Api.SendTextMessageAsync(chatId: id, text: message, replyMarkup: customMenu, disableWebPagePreview: true, parseMode: parseMode, messageThreadId: messageThreadId);
            }
            else
            {
                return Api.SendTextMessageAsync(chatId: id, text: message, disableWebPagePreview: true, parseMode: parseMode, messageThreadId: messageThreadId);
            }
        }

        internal Task<Message> SendMessageToUser(string message, long id, bool clearKeyboard = false, InlineKeyboardMarkup customMenu = null, ParseMode parseMode = ParseMode.Html, int? messageThreadId = null)
        {
            //MessagesSent++;
            //message = message.Replace("`",@"\`");
            if (clearKeyboard)
            {
                //var menu = new ReplyKeyboardRemove() { RemoveKeyboard = true };
                return Api.SendTextMessageAsync(chatId: id, text: message, replyMarkup: customMenu, disableWebPagePreview: true, parseMode: parseMode, messageThreadId: messageThreadId);
            }
            else if (customMenu != null)
            {
                return Api.SendTextMessageAsync(chatId: id, text: message, replyMarkup: customMenu, disableWebPagePreview: true, parseMode: parseMode, messageThreadId: messageThreadId);
            }
            else
            {
                return Api.SendTextMessageAsync(chatId: id, text: message, disableWebPagePreview: true, parseMode: parseMode, messageThreadId: messageThreadId);
            }
        }

        internal GameInfo GetGroupNodeAndGame(long id)
        {
            var node = Nodes.ToList().FirstOrDefault(n => n.Games.Any(g => g.GroupId == id))?.Games.FirstOrDefault(x => x.GroupId == id);
            if (node == null)
                node = Nodes.ToList().FirstOrDefault(n => n.Games.Any(g => g.GroupId == id))?.Games.FirstOrDefault(x => x.GroupId == id);
            if (node == null)
                node = Nodes.ToList().FirstOrDefault(n => n.Games.Any(g => g.GroupId == id))?.Games.FirstOrDefault(x => x.GroupId == id);
            return node;
        }
        */

        private Group MakeDefaultGroup(IChannel channel, String createdBy)
        {
            return new Group
            {
                PlatformId = channel.Id,
                Name = channel.Name,
                Language = "English",
                BotInGroup = true,
                ShowRoles = true,
                Mode = "Player",
                DayTime = Settings.TimeDay,
                LynchTime = Settings.TimeLynch,
                NightTime = Settings.TimeNight,
                AllowFool = true,
                AllowTanner = true,
                AllowCult = true,
                DisableFlee = false,
                MaxPlayers = 35,
                CreatedBy = createdBy,
                AllowExtend = false,
                MaxExtend = 60,
                EnableSecretLynch = false,
                ShowRolesEnd = "All",
                Flags = (long)(GroupDefaults.LoadDefaults())
            };
        }

        private void GetChannelGameAndNode(IChannel channel, out GameInfo game, out Node node)
        {
            game = null;
            node = null;

            lock (this.Nodes)
            {
                //check nodes to see if player is in a game
                game = this.GetChannelGame(channel);

                if (game != null)
                    node = this.GetGameNode(game);
            }
        }

        private void GetPlayerGameAndNode(IUser channel, out GameInfo game, out Node node)
        {
            game = null;
            node = null;

            lock (this.Nodes)
            {
                //check nodes to see if player is in a game
                game = this.GetPlayerGame(channel);

                if (game != null)
                    node = this.GetGameNode(game);
            }
        }

        private GameInfo GetChannelGame(IChannel channel)
        {
            return this.Nodes.SelectMany(n => n.Games).FirstOrDefault(g => g.ChannelId == channel.Id);
        }

        private GameInfo GetPlayerGame(IUser user)
        {
            return this.Nodes.SelectMany(o => o.Games).FirstOrDefault(g => g.Users.Contains(user.PlatformId));
        }

        private Node GetGameNode(GameInfo game)
        {
            return this.Nodes.FirstOrDefault(n => n.Games.Any(g => g.Id == game.Id));
        }

        /// <summary>
        /// Gets the node with the least number of current games
        /// </summary>
        /// <returns>Best node, or null if no nodes</returns>
        public Node GetBestAvailableNode()
        {
            //make sure we remove bad nodes first
            foreach (var n in Nodes.Where(x => x.TcpClient.Connected == false).ToList())
            {
                Nodes.Remove(n);
            }

            return Nodes.Where(x => x.ShuttingDown == false && x.CurrentGames < Settings.MaxGamesPerNode).OrderBy(x => x.CurrentGames).FirstOrDefault(); //if this is null, there are no nodes
        }

        private async Task ProcessActionResponse(GameCommand command, NodeCommandMessage callback)
        {
            this.MessagesReceived++;

            Node node;

            lock (this.Nodes)
            {
                this.GetPlayerGameAndNode(command.User, out var game, out node);

                if (game == null || node == null)
                    return; // TODO: Show error?

                if (command.Channel == null || command.Channel.Id != game.ChannelId)
                {
                    // Channel in the command is probably a DM channel. Replace it with the game channel
                    var platform = this.ServiceProvider.GetRequiredKeyedService<IGamePlatform>(game.PlatformName);
                    command.Channel = platform.ChannelFactory.GetChannel(game.ChannelId, game.ChannelName);
                }
            }

            var info = JsonSerializer.Serialize(callback, callback.GetType());
            node.Broadcast(info);
        }
    }
}

