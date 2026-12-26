using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Xml.Linq;
using Microsoft.Extensions.DependencyInjection;

using Shared;
using Shared.Commands;
using Shared.Helpers;
using Shared.Hosting;
using Shared.Interfaces;

using TcpData;
using TcpFramework;
using Message = TcpFramework.Message;

using Werewolf_Node.Helpers;
using Werewolf_Node.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;

namespace Werewolf_Node
{
    partial class Node: WorkerService
    {
        private static System.Timers.Timer LanguageTimer;

        internal static SimpleTcpClient Client;
        internal static Boolean Running = true;
        internal static Boolean IsShuttingDown = false;
        internal static HashSet<Werewolf> Games { get; } = new HashSet<Werewolf>();
        internal static Int32 GamesStarted = 0;

        internal static readonly DateTime StartupTime = DateTime.Now;

        internal static Int32 DupGamesKilled = 0;
        internal static Int32 TotalPlayers = 0;

        private IServiceProvider ServiceProvider { get; }
        private IConfiguration Configuration { get; }
        private ILogger<Node> Log { get; }
        private IGamePlatform Platform { get; }
        private Dictionary<String, Type> MessageTypes { get; }

        public Node(IServiceProvider serviceProvider, IConfiguration configuration, ILogger<Node> log)
        {
            this.ServiceProvider = serviceProvider;
            this.Configuration = configuration;
            this.Log = log;

            this.Platform = this.ServiceProvider.GetRequiredService<IGamePlatform>();
            this.MessageTypes = ReflectionHelper.GetTypesImplementingAbstract<NodeCommandMessage>(typeof(NodeCommandMessage).Assembly).ToDictionary(o => o.Name, o => o);

            LanguageHelper.LoadAllLanguages();
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            this.SetTimer();
            this.Connect();

            await base.StartAsync(cancellationToken);
        }

        private void SetTimer()
        {
            // Create a timer with a 20 minute interval.
            LanguageTimer = new System.Timers.Timer(1000 * 60 * 20); // 20 mins

            // Hook up the Elapsed event for the timer. 
            LanguageTimer.Elapsed += this.OnLanguageTimerElapsed;
            LanguageTimer.Enabled = true;
        }

        private void OnLanguageTimerElapsed(Object source, ElapsedEventArgs e)
        {
            LanguageHelper.LoadAllLanguages();

#if DEBUG
            if (this.Platform.DebugChannel != null)
                this.Platform.SendMessageToChannel(this.Platform.DebugChannel, new GameMessage("Node Reload Language Files...")).GetAwaiter().GetResult();
            //Send("Node Reload Language Files...", -1001077134233).Wait();
#endif
        }

        private static void ClientOnDelimiterDataReceived(Object sender, Message message)
        {
            //if (message.MessageString != "ping")
            //    Console.WriteLine(message.MessageString);
        }

        private async void ClientOnDataReceived(Object sender, Message message)
        {
            if (message?.MessageString == null)
                return;

            var messages = message.MessageString.Split('\u0013');

            foreach (var msg in messages)
            {
                try
                {
                    if (msg == "ping" || String.IsNullOrWhiteSpace(msg))
                        return; //ignore

                    string jType = null;

                    try
                    {
                        using var document = JsonDocument.Parse(msg);
                        jType = document.RootElement.TryGetProperty("JType", out var typeProperty)
                            ? typeProperty.GetString()
                            : null;
                    }
                    catch (Exception)
                    {
                        //Bot.SendTextMessage(Settings.MainChatId, e.Message);
                        continue;
                    }

                    if (jType != null && this.MessageTypes.ContainsKey(jType))
                    {
                        var callbackType = this.MessageTypes[jType];
                        var callback = (NodeCommandMessage)JsonSerializer.Deserialize(msg, callbackType);

                        var userPlatform = this.ServiceProvider.GetKeyedService<IGamePlatform>(callback.User.PlatformName); // This action could be executed by a bot. Make sure we get the right platform
                        var user = userPlatform.UserFactory.GetUser(callback.User.PlatformId, callback.User.Name);
                        var source = userPlatform.CallbackSourceFactory.DeserializeSource(callback.Source);

                        Type handlerType = null;
                        MethodInfo method = null;
                        Object[] parameters = null;

                        switch (callback.Destination)
                        {
                            case NodeMessageDestination.Node:
                                handlerType = typeof(INodeMessageHandler<>).MakeGenericType(callbackType);
                                method = handlerType.GetMethod(nameof(INodeMessageHandler<>.ProcessMessage) ??
                                      throw new InvalidOperationException($"HandleAsync not found on {handlerType.Name}"));

                                parameters = [callback];

                                break;
                            case NodeMessageDestination.Game:
                                handlerType = typeof(IGameMessageHandler<>).MakeGenericType(callbackType);
                                method = handlerType.GetMethod(nameof(IGameMessageHandler<>.ProcessMessage) ??
                                      throw new InvalidOperationException($"HandleAsync not found on {handlerType.Name}"));

                                var game = callback.Channel == null
                                    ? null
                                    : Games.FirstOrDefault(g =>
                                        g.Channel.Platform.PlatformName == callback.Channel.PlatformName &&
                                        g.Channel.Id == callback.Channel.PlatformId);

                                if (game == null)
                                {
                                    // Fallback to lookup through user
                                    game = Games.FirstOrDefault(g => g.Players.Any(p => p.User.Equals(callback.User)));

                                    if (game == null)
                                    {
                                        await user.Platform.SendMessageToUser(user,
                                            new GameMessage("Processing action failed. No active game found for the channel")
                                            {
                                                ReplySource = source
                                            });

                                        continue;
                                    }
                                }

                                parameters = [callback, game];
                                break;
                        }

                        if (handlerType == null || method == null)
                            continue;

                        var service = this.ServiceProvider.GetService(handlerType);

                        if (service == null)
                        {
                            await user.Platform.SendMessageToUser(user,
                                new GameMessage("Processing action failed. Action currently not implemented.")
                                {
                                    ReplySource = source
                                });

                            continue;
                        }

                        await (Task)method.Invoke(service, parameters)!;
                    }
                }
                catch (Exception e)
                {
                    this.Log.LogWarning(e.Message + "\n" + msg);

                    try
                    {
                        Directory.CreateDirectory(Path.Combine(Program.RootDirectory, "ReceiveErrors"));

                        using (var sw = new StreamWriter(Path.Combine(Program.RootDirectory, "ReceiveErrors", "error.log"), true))
                        {
                            sw.WriteLine(e.Message + Environment.NewLine + message.MessageString + Environment.NewLine +
                                         e.StackTrace);
                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }
        }        

        public void RemoveGame(Werewolf werewolf)
        {
            try
            {
                if (werewolf?.Players != null)
                {
                    TotalPlayers += werewolf.Players.Count();
                }
                if (werewolf != null)
                {
                    werewolf.MessageQueueing = false; // shut off the queue to be sure
                    Games.Remove(werewolf);
                    //kill the game completely
                    werewolf.Dispose();
                    werewolf = null;
                }

            }
            catch (Exception ex)
            {
                this.Log.LogError(ex, $"Error in RemoveGame");
            }
        }

        internal void Connect()
        {
            Client = new SimpleTcpClient();
            Client.DataReceived += ClientOnDataReceived;
            Client.DelimiterDataReceived += ClientOnDelimiterDataReceived;

            //connection lost, let's try to reconnect
            while (Client.TcpClient == null || !Client.TcpClient.Connected)
            {
                try
                {
                    Client.Connect(this.Configuration["BotIp"], Convert.ToInt32(this.Configuration["BotNodeConnectionListenerPort"]));
                    var regInfo = new ClientRegistrationInfo { ClientId = Program.ClientId };
                    var json = JsonSerializer.Serialize(regInfo);
                    Client.WriteLine(json);
                }
                catch (Exception ex)
                {
                    while (ex.InnerException != null)
                        ex = ex.InnerException;

                    this.Log.LogError(ex, $"Error in reconnect");
                }

                Thread.Sleep(100);
            }
        }

        /// <summary>
        /// Main class loop. Iterates through all running games and sends an update to the Control.
        /// </summary>
        /// <returns></returns>
        protected override async Task Execute()
        {
            if ((DateTime.Now - StartupTime).Hours > 10)
                IsShuttingDown = true;

            var infoGathered = false;

            if (IsShuttingDown && Games.Count == 0)
            {
                Thread.Sleep(5000);
                //Running = false;
                Environment.Exit(0);
                return;
            }

            //monitor the tcp connection to keep it open
            try
            {
                var games = Games.ToList();

                var info = new NodeInfo
                {
                    Games = new HashSet<GameInfo>(),
                    ClientId = Program.ClientId,
                    CurrentGames = games.Count,
                    CurrentPlayers = games.Sum(x => x?.Players?.Count ?? 0),
                    DuplicateGamesRemoved = DupGamesKilled,
                    ThreadCount = 0,//Process.GetCurrentProcess().Threads.Count,
                                    //TotalGames = GamesStarted,
                                    //TotalPlayers = games.Sum(x => x.Players?.Count ?? 0) + TotalPlayers,
                    Uptime = DateTime.Now - StartupTime,
                    Version = Program.Version.FileVersion,
                    ShuttingDown = IsShuttingDown,
                    MessagesSent = Platform.MessagesSent
                };

                foreach (var g in games)
                {
                    if (g?.Players == null)
                    {
                        try
                        {
                            Games.Remove(g);
                        }
                        catch
                        {
                            // ignored, it was already removed
                        }
                        continue;
                    }

                    var gi = new GameInfo(g.Id, this.Platform, g.Channel, Program.ClientId)
                    {
                        Language = g.Language.Name,
                        ChannelName = g.Channel.Name,
                        State = g.State,
                        Users = g.Players != null ? [.. g.Players.Where(x => !x.IsDead).Select(x => x.User.PlatformId)] : [],
                        PlayerCount = g.Players?.Count ?? 0
                    };

                    info.Games.Add(gi);
                }

                var json = JsonSerializer.Serialize(info);
                infoGathered = true;
                Client.WriteLine(json);
            }
            catch (Exception e)
            {
                while (e.InnerException != null)
                    e = e.InnerException;

                this.Log.LogError(e, $"Error in KeepAlive");

                if (infoGathered) //only disconnect if tcp error
                {
                    if (Client != null)
                    {
                        try
                        {
                            Client.DataReceived -= ClientOnDataReceived;
                            Client.DelimiterDataReceived -= ClientOnDelimiterDataReceived;
                            Client.Disconnect();
                        }
                        catch
                        {
                            // ignored
                        }
                    }

                    Connect();
                }
            }

            Thread.Sleep(500);
        }
    }
}
