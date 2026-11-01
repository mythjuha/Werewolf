using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Xml.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Werewolf_Node.Helpers;
using Werewolf_Node.Models;

using TcpFramework;

using Message = TcpFramework.Message;
using Shared.Interfaces;

namespace Werewolf_Node
{
    class Node: IHostedService
    {
        internal static IGamePlatform GamePlatform { get; private set; }
        internal static IUser Me { get; private set; }

        private static System.Timers.Timer aTimer;

        internal static SimpleTcpClient Client;
        internal static Boolean Running = true;
        internal static HashSet<Werewolf> Games = new HashSet<Werewolf>();
        //internal static TelegramBotClient Bot;
        //internal static User Me;
        //internal static Random R = new Random();
        internal static Boolean IsShuttingDown = false;
        //internal static List<long> GroupInitializing = new List<long>();
        //private static werewolfEntities DB;
        internal static readonly DateTime StartupTime = DateTime.Now;
        //internal static DateTime IgnoreTime = DateTime.UtcNow.AddSeconds(10);
        //internal static bool SendGifIds = false;
        //internal static int CommandsReceived = 0;
        internal static Int32 GamesStarted = 0;
        //internal static int Para = 129046388;
        //internal static long ErrorGroup = -1001098399855;
        internal static Int32 DupGamesKilled = 0;
        internal static Int32 TotalPlayers = 0;

#if DEBUG
        internal static string LanguageDirectory => Path.GetFullPath(Path.Combine(Program.RootDirectory, @"..\..\..\Languages"));
#else
        internal static string LanguageDirectory => Path.GetFullPath(Path.Combine(Program.RootDirectory, @"..\..\Languages"));
#endif
        //internal static string TempLanguageDirectory => Path.GetFullPath(Path.Combine(Program.RootDirectory, @"..\..\TempLanguageFiles"));
        internal static Dictionary<string, LangFile> Languages { get; } = new Dictionary<string, LangFile>();

        internal static XDocument English;
        internal const string MasterLanguage = "English.xml";

        public IServiceProvider ServiceProvider { get; }

        public Node(IServiceProvider serviceProvider)
        {
            this.ServiceProvider = serviceProvider;

            English = XDocument.Load(Path.Combine(LanguageDirectory, MasterLanguage));
            GamePlatform = this.ServiceProvider.GetRequiredService<IGamePlatform>();
        }

        private static void SetTimer()
        {
            // Create a timer with a two second interval.
            aTimer = new System.Timers.Timer(1000 * 60 * 20); // 20 mins

            // Hook up the Elapsed event for the timer. 
            aTimer.Elapsed += OnTimedEvent;
            aTimer.AutoReset = true;
            aTimer.Enabled = true;
        }

        private static void OnTimedEvent(Object source, ElapsedEventArgs e)
        {
            LoadLanguages();

#if DEBUG
            GamePlatform.SendMessageToChannel(GamePlatform.DebugChannel, new GameMessage("Node Reload Language Files..."));
            //Send("Node Reload Language Files...", -1001077134233).Wait();
#endif
        }

        private static void LoadLanguages()
        {
            foreach (var file in Directory.GetFiles(LanguageDirectory, "*.xml"))
            {
                var langFile = new LangFile(file);
                var key = Path.GetFileNameWithoutExtension(file);
                if (Languages.ContainsKey(key)) Languages[key] = langFile;
                else Languages.Add(key, langFile);
            }
        }

        private static void ReloadLang(string langName)
        {
            Languages[langName] = new LangFile(Path.Combine(LanguageDirectory, langName + ".xml"));
        }

        private static void ClientOnDelimiterDataReceived(object sender, Message message)
        {
            //if (message.MessageString != "ping")
            //    Console.WriteLine(message.MessageString);
        }

        private void ClientOnDataReceived(object sender, Message message)
        {
            try
            {
                var messages = message.MessageString.Split('\u0013');

                foreach (var msg in messages)
                {
                    if (msg == "ping" || String.IsNullOrWhiteSpace(msg)) return; //ignore

                    string t = null;

                    try
                    {
                        using var document = JsonDocument.Parse(msg);
                        t = document.RootElement.TryGetProperty("JType", out var typeProperty)
                            ? typeProperty.GetString()
                            : null;
                    }
                    catch (Exception)
                    {
                        //Bot.SendTextMessage(Settings.MainChatId, e.Message);
                        continue;
                    }

                    Werewolf game;
                    IChannel channel;
                    IUser user;

                    if (t != null)
                    {
                        Console.WriteLine(t);

                        switch (t)
                        {
                            case "PlayerJoinInfo":
                                var pji = JsonSerializer.Deserialize<PlayerJoinInfo>(msg);
                                user = this.ServiceProvider.GetRequiredService<IUserFactory>().GetUser(pji.UserId);
                                game = Games.FirstOrDefault(x => x.Guid == pji.GameId);
                                game?.AddPlayer(user);
                                break;
                            case "GameStartInfo":
                                var gsi = JsonSerializer.Deserialize<GameStartInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(gsi.ChannelId);

                                try
                                {
                                    //double check we don't already have a game...
                                    game = Games.FirstOrDefault(x => x.Channel == channel);

                                    if (game != null)
                                    {
                                        game.ShowJoinButton();
                                    }
                                    else
                                    {
                                        user = this.ServiceProvider.GetRequiredService<IUserFactory>().GetUser(gsi.UserId);
                                        game = new Werewolf(GamePlatform, channel, user, gsi.GameMode);
                                        Games.Add(game);
                                        GamesStarted++;
                                    }
                                }
                                catch (Exception e)
                                {
                                    GamePlatform.SendMessageToChannel(GamePlatform.ErrorChannel,
                                        new GameMessage($"Error Occured during Node <code>{Program.ClientId}</code> processing <code>GameStartInfo</code>:\n\n{e.ToString()}\n\nData:\n{gsi.ToString()}", Shared.TextMode.Html));

                                    //Bot.SendTextMessageAsync(chatId: ErrorGroup, text: $"Error Occured during Node <code>{ClientId}</code> processing <code>GameStartInfo</code>:\n\n{e.ToString()}\n\nData:\n{gsi.ToString()}", parseMode: ParseMode.Html);
                                }
                                break;
                            case "ForceStartInfo":
                                var fsi = JsonSerializer.Deserialize<ForceStartInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(fsi.GroupId);
                                game = Games.FirstOrDefault(x => x.Channel == channel);
                                game?.ForceStart();
                                break;
                            //case "ReplyInfo":
                            //    var ri = JsonSerializer.Deserialize<ReplyInfo>(msg);
                            //    game =
                            //        Games.FirstOrDefault(
                            //            x => x.Players.Any(p => p.TeleUser.Id == ri.Update.Message.From.Id && !p.IsDead));
                            //    game?.HandleReply(ri.Update);
                            //    break;
                            case "CallbackInfo":
                                var ci = JsonSerializer.Deserialize<CallbackInfo>(msg);
                                game =
                                    Games.FirstOrDefault(
                                        x => //x.Players?.Any(p => p != null && !p.IsDead && p.TeleUser.Id == ci.Query.From.Id) ?? false);
                                            x.Guid == ci.GameId);
                                game?.HandleReply(ci.Query);
                                break;
                            case "PlayerListRequestInfo":
                                var plri = JsonSerializer.Deserialize<PlayerListRequestInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(plri.GroupId);
                                game = Games.FirstOrDefault(x => x.Channel == channel);
                                game?.OutputPlayers();
                                break;
                            case "PlayerFleeInfo":
                                var pfi = JsonSerializer.Deserialize<PlayerFleeInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(pfi.GroupId);
                                user = this.ServiceProvider.GetRequiredService<IUserFactory>().GetUser(pfi.UserId);
                                game = Games.FirstOrDefault(x => x.Channel == channel);
                                game?.RemovePlayer(user);
                                break;
                            case "LoadLangInfo":
                                var lli = JsonSerializer.Deserialize<LoadLangInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(lli.GroupId);
                                game = Games.FirstOrDefault(x => x.Channel == channel);
                                game?.LoadLanguage(lli.FileName);
                                break;
                            case "PlayerSmiteInfo":
                                var psi = JsonSerializer.Deserialize<PlayerSmiteInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(psi.GroupId);
                                game = Games.FirstOrDefault(x => x.Channel == channel);
                                game?.FleePlayer(psi.UserId);
                                break;
                            case "UpdateNodeInfo":
                                var uni = JsonSerializer.Deserialize<UpdateNodeInfo>(msg);
                                IsShuttingDown = true;
                                if (uni.Kill)
                                {
                                    //force kill
                                    Environment.Exit(1);
                                }
                                break;
                            case "SkipVoteInfo":
                                var svi = JsonSerializer.Deserialize<SkipVoteInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(svi.GroupId);
                                game = Games.FirstOrDefault(x => x.Channel == channel);
                                game?.SkipVote();
                                break;
                            case "GameKillInfo":
                                var gki = JsonSerializer.Deserialize<GameKillInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(gki.GroupId);
                                game = Games.FirstOrDefault(x => x.Channel == channel);
                                game?.Kill();
                                break;
                            case "GetGameInfo":
                                var ggi = JsonSerializer.Deserialize<GetGameInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(ggi.GroupId);
                                game = Games.FirstOrDefault(x => x.Channel == channel);
                                if (game == null)
                                    message.Reply("null");
                                //build our response
                                var gi = new GameInfo
                                {
                                    Language = game.Language,
                                    ChatGroup = game.Channel.Name,
                                    GroupId = game.Channel.Id,
                                    NodeId = Program.ClientId,
                                    Guid = game.Guid,
                                    Cycle = game.Time,
                                    State = game.IsRunning ? GameState.Running : game.IsJoining ? GameState.Joining : GameState.Dead,
                                    Users = new HashSet<long>(game.Players?.Where(x => !x.IsDead)?.Select(x => x.User.Id) ?? [0]),
                                    Players = game.Players?.Select(x => new 
                                    {
                                        Bitten = x.Bitten?"Yes":"No",
                                        x.Bullet,
                                        Choice = game.Players.FirstOrDefault(p => p.Id == x.Choice)?.Name,
                                        CurrentQuestion = x.CurrentQuestion?.QType.ToString(),
                                        x.DonationLevel,
                                        IsDead = x.IsDead?"Yes":"No",
                                        x.Name,
                                        LoverId = game.Players.FirstOrDefault(p => p.Id == x.LoverId)?.Name,
                                        PlayerRole = x.PlayerRole.ToString(),
                                        Team = x.Team.ToString(),
                                        x.Votes,
                                        x.Id
                                    })
                                };
                                message.Reply(JsonSerializer.Serialize(gi));
                                break;
                            case "ExtendTimeInfo":
                                var eti = JsonSerializer.Deserialize<ExtendTimeInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(eti.GroupId);
                                game = Games.FirstOrDefault(x => x.Channel == channel);
                                game?.ExtendTime(eti.User, eti.Admin, eti.Seconds);
                                break;
                            case "JoinButtonRequestInfo":
                                var jbri = JsonSerializer.Deserialize<JoinButtonRequestInfo>(msg);
                                channel = this.ServiceProvider.GetRequiredService<IChannelFactory>().GetChannel(jbri.GroupId);
                                game = Games.FirstOrDefault(x => x.Channel == channel);
                                game?.ShowJoinButton();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine(jbri.GroupId);
                                Console.ForegroundColor = ConsoleColor.Gray;
                                break;
                            case "ReloadLangInfo":
                                var rli = JsonSerializer.Deserialize<ReloadLangInfo>(msg);
                                ReloadLang(rli.LangName);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Reloaded language file: " + rli.LangName);
                                Console.ForegroundColor = ConsoleColor.Gray;
                                break;
                            default:
                                Console.WriteLine(msg);
                                break;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message + "\n" + message.MessageString);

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

        public static void RemoveGame(Werewolf werewolf)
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
                Console.WriteLine($"Error in RemoveGame: " + ex.Message);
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
                    Client.Connect(Settings.ServerIP, Settings.Port);
                    var regInfo = new ClientRegistrationInfo { ClientId = Program.ClientId };
                    var json = JsonSerializer.Serialize(regInfo);
                    Client.WriteLine(json);
                }
                catch (Exception ex)
                {
                    while (ex.InnerException != null)
                        ex = ex.InnerException;
                    Console.WriteLine($"Error in reconnect: {ex.Message}\n{ex.StackTrace}\n");
                }

                Thread.Sleep(100);
            }
        }

        public void KeepAlive()
        {
            string ver = Program.Version.FileVersion;
            
            Connect();

            while (Running)
            {
                if ((DateTime.Now - StartupTime).Hours > 10)
                    IsShuttingDown = true;

                var infoGathered = false;

                if (Games == null || (IsShuttingDown && Games.Count == 0))
                {
                    Thread.Sleep(5000);
                    //Running = false;
                    Environment.Exit(0);
                    return;
                }
                //monitor the tcp connection to keep it open
                try
                {
                    if (Games == null)
                    {
                        //uhhhhhhhhh  ok.....
                        continue;
                    }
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
                        Version = ver,
                        ShuttingDown = IsShuttingDown,
                        MessagesSent = GamePlatform.MessagesSent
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
                        var gi = new GameInfo
                        {
                            Language = g.Language,
                            ChatGroup = g.Channel.Name,
                            GroupId = g.Channel.Id,
                            NodeId = Program.ClientId,
                            Guid = g.Guid,
                            State = g.IsRunning ? GameState.Running : g.IsJoining ? GameState.Joining : GameState.Dead,
                            Users = g.Players != null ? new HashSet<long>(g.Players.Where(x => !x.IsDead).Select(x => x.User.Id)) : new HashSet<long>(),
                            PlayerCount = g.Players?.Count ?? 0
                            //Players = new HashSet<IPlayer>(g.Players)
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
                    Console.WriteLine($"Error in KeepAlive: {e.Message}\n{e.StackTrace}\n");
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

        public Task StartAsync(CancellationToken cancellationToken)
        {
            LoadLanguages();
            SetTimer();

            Me = GamePlatform.GetCurrentUser().Result;

            new Thread(KeepAlive).Start();

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
