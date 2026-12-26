using Werewolf.Database;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Werewolf.Helpers;
using Werewolf.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using Werewolf.Control.Handler;
using Werewolf.Control.Helpers;

namespace Werewolf.Control
{
    partial class Control: IHostedService
    {
        internal static IConfiguration Configuration { get; private set; }
        internal static ILogger<Control> Log { get; private set; }

        public IServiceProvider ServiceProvider { get; }
        public TCP Tcp { get; set; }
        public Bot Bot { get; set; }

        internal static bool Running = true;
        //private static bool _writingInfo = false;
        internal static List<long> MessagesReceived = new List<long>();
        internal static List<long> MessagesProcessed = new List<long>();
        internal static List<long> MessagesSent = new List<long>();
        private static long _previousMessages, _previousMessagesTx, _previousMessagesRx;
        internal static float MessagePxPerSecond, MessageRxPerSecond, MessageTxPerSecond;
        internal static int NodeMessagesSent = 0;
        private static System.Timers.Timer _timer;
        public static int MaxGames;
        public static DateTime MaxTime = DateTime.MinValue;
        public static bool MaintenanceMode = false;
#if BETA
        public static bool BetaUnlocked = false;
#endif
        internal static string XsollaLink = null;
        internal static string XsollaApiId = null;
        internal static string XsollaApiKey = null;
        internal static int? xsollaProjId = 0;
        internal static readonly HttpClient xsollaClient = new HttpClient();
        internal const string MasterLanguage = "English.xml";

        public Control(IServiceProvider serviceProvider, IConfiguration configuration, ILogger<Control> logger)
        {
            Configuration = configuration;
            Log = logger;
            this.ServiceProvider = serviceProvider;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            // Load the TCP and Bot services in the start method and not in the constructor, to avoid circular dependency issues with the DI container.
            this.Tcp = this.ServiceProvider.GetRequiredService<TCP>();
            this.Bot = this.ServiceProvider.GetRequiredService<Bot>();

            XsollaLink = Configuration["XsollaLink"];
            XsollaApiId = Configuration["XsollaApiId"];
            XsollaApiKey = Configuration["XsollaApiKey"];
            xsollaProjId = int.TryParse(Configuration["XsollaProjId"], out var projectId) ? projectId : 0;
            xsollaClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{XsollaApiId}:{XsollaApiKey}")));

            //Initialize the TCP connections
            this.Tcp.Initialize();

            //Let the nodes reconnect
            Thread.Sleep(1000);

            //initialize EF before we start receiving
            using (var db = new WWCoreContext())
            {
                var count = db.GlobalBans.Count();
            }

#if BETA
            BetaUnlocked = File.Exists(Path.Combine(Bot.RootDirectory, ".betaunlocked"));
#endif

            //start up the bot
            Task.Run(() => Bot.Initialize(Program.UpdateId));

            //new Thread(() => Bot.Initialize(Program.UpdateId)).Start();
            new Thread(NodeMonitor).Start();

            new Thread(UpdateHandler.SpamDetection).Start();
            new Thread(UpdateHandler.BanMonitor).Start();

            _timer = new System.Timers.Timer();
            _timer.Elapsed += new ElapsedEventHandler(TimerOnTick);
            _timer.Interval = 1000;
            _timer.Enabled = true;

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        private void TimerOnTick(object sender, EventArgs eventArgs)
        {
            try
            {
                var newMessages = Bot.MessagesProcessed - _previousMessages;
                _previousMessages = Bot.MessagesProcessed;
                MessagesProcessed.Insert(0, newMessages);
                if (MessagesProcessed.Count > 60)
                    MessagesProcessed.RemoveAt(60);
                MessagePxPerSecond = MessagesProcessed.Max();

                newMessages = (Bot.MessagesSent + NodeMessagesSent) - _previousMessagesTx;
                _previousMessagesTx = (Bot.MessagesSent + NodeMessagesSent);
                MessagesSent.Insert(0, newMessages);
                if (MessagesSent.Count > 60)
                    MessagesSent.RemoveAt(60);
                MessageTxPerSecond = MessagesSent.Max();

                newMessages = Bot.MessagesReceived - _previousMessagesRx;
                _previousMessagesRx = Bot.MessagesReceived;
                MessagesReceived.Insert(0, newMessages);
                if (MessagesReceived.Count > 60)
                    MessagesReceived.RemoveAt(60);
                MessageRxPerSecond = MessagesReceived.Max();
            }
            catch
            {
                // ignored
            }
        }

        internal static string GetVersion()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
            string version = fvi.FileVersion;
            DateTime dt = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Local).AddDays(fvi.ProductBuildPart).AddSeconds(fvi.ProductPrivatePart * 2).ToLocalTime();
            return "Current Version: " + version + Environment.NewLine + "Build time: " + dt + " (Central)";
        }

        internal string GetFullInfo()
        {
            var nodes = Bot.Nodes.OrderBy(x => x.Version).ToList();
            NodeMessagesSent = nodes.Sum(x => x.MessagesSent);
            var currentPlayers = nodes.Sum(x => x.CurrentPlayers);
            var currentGames = nodes.Sum(x => x.CurrentGames);
            //var NumThreads = Process.GetCurrentProcess().Threads.Count;
            var uptime = DateTime.UtcNow - Bot.StartTime;
            var messagesRx = Bot.MessagesProcessed;
            var commandsRx = Bot.CommandsReceived;
            var messagesTx = nodes.Sum(x => x.MessagesSent) + Bot.MessagesSent;

            if (currentGames > MaxGames)
            {
                MaxGames = currentGames;
                MaxTime = DateTime.UtcNow;
            }
            //Threads: {NumThreads}\t
            var msg = 
                $"`Uptime   : {uptime}`\n" +
                $"`Nodes    : {nodes.Count}`\n" +
                $"`Players  : {currentPlayers}`\n" +
                $"`Games    : {currentGames}`\n" +
                $"`Msgs Rx  : {messagesRx}`\n" +
                $"`Cmds Rx  : {commandsRx}`\n" +
                $"`Msgs Tx  : {messagesTx}`\n" +
                $"`MPS (IN) : {MessagePxPerSecond}`\n" +
                $"`MPS (OUT): {MessageTxPerSecond}`\n" +
                $"`Max Games: {MaxGames} at {MaxTime.ToString("T")}`\n\n";


            try
            {
                msg = nodes.Aggregate(msg,
                    (current, n) =>
                        current +
                        $"`{(n.ShuttingDown ? "X " : "  ")}{n.ClientId}`\n`  {n.Version}` - *Games: {n.Games.Count}*\n");
            }
            catch
            {
                // ignored
            }

            return msg;
        }

        private void NodeMonitor()
        {
            //wait a bit to allow nodes to register
            Thread.Sleep(2000);

            var hasInteractiveConsole = !Console.IsOutputRedirected;
            if (hasInteractiveConsole)
                Console.Clear();

#if !DEBUG
            new Task(Updater.MonitorUpdates).Start();
#endif
            while (Running)
            {
                try
                {
                    var Nodes = Bot.Nodes.OrderBy(x => x.Version).ToList();
                    NodeMessagesSent = Nodes.Sum(x => x.MessagesSent);
                    var CurrentPlayers = Nodes.Sum(x => x.CurrentPlayers);
                    var CurrentGames = Nodes.Sum(x => x.CurrentGames);
                    var TotalPlayers = Nodes.Sum(x => x.TotalPlayers);
                    var TotalGames = Nodes.Sum(x => x.TotalGames);
                    //var NumThreads = Process.GetCurrentProcess().Threads.Count;
                    var Uptime = DateTime.UtcNow - Bot.StartTime;
                    var MessagesRx = Bot.MessagesReceived;
                    var CommandsRx = Bot.MessagesProcessed;
                    var MessagesTx = Nodes.Sum(x => x.MessagesSent) + Bot.MessagesSent;

                    if (CurrentGames > MaxGames)
                    {
                        MaxGames = CurrentGames;
                        MaxTime = DateTime.UtcNow;
                    }

                    //Threads: {NumThreads}\t
                    var msg =
                        $"Connected Nodes: {Nodes.Count}  \n" +
                        $"Current Players: {CurrentPlayers}  \tCurrent Games: {CurrentGames}  \n" +
                        //$"Total Players: {TotalPlayers}  \tTotal Games: {TotalGames}  \n" +
                        $"Uptime: {Uptime}\n" +
                        $"Messages Rx: {MessagesRx}\tCommands Rx: {CommandsRx}\tMessages Tx: {MessagesTx}\n" +
                        $"Messages Per Second (IN): {MessagePxPerSecond}\tMessage Per Second (OUT): {MessageTxPerSecond}\t\n" +
                        $"Max Games: {MaxGames} at {MaxTime.ToString("T")}\t\n\n";


                    try
                    {
                        msg = Nodes.Aggregate(msg,
                            (current, n) =>
                                current +
                                $"{(n.ShuttingDown ? "X " : "  ")}{n.ClientId} - {n.Version} - Games: {n.Games.Count}\t\n");
                    }
                    catch
                    {
                        // ignored
                    }

                    if (hasInteractiveConsole)
                    {
                        msg += new string(' ', Console.WindowWidth);
                        msg += Environment.NewLine + new string(' ', Console.WindowWidth);

                        //now dump all this to the console
                        Console.CursorTop = 0;
                        Console.CursorLeft = 0;
                    }

                    Console.WriteLine(msg);
                    //put the cursor back;
                    //Console.CursorTop = ypos;
                    //Console.CursorLeft = xpos;
                    //_writingInfo = false;


//#if !DEBUG
                    //now, let's manage our nodes.
                    if (Nodes.All(x => x.Games.Count <= Settings.ShutDownNodesAt & !x.ShuttingDown) && Nodes.Count > 1)
                    {
                        //we have too many nodes running, kill one.
                        Nodes.First().ShutDown();
                    }

                    if (!MaintenanceMode)
                    {
                        if (Nodes.Where(x => !x.ShuttingDown).All(x => x.Games.Count >= Settings.NewNodeThreshhold))
                        {
                            // all nodes are busy, let's start a new one
                            this.StartNodes(1);
                            Thread.Sleep(5000); //give the node time to register
                        }

                        if (Nodes.All(x => x.ShuttingDown)) //replace nodes
                        {
                            // All nodes are shutting down, most likely because an update was detected. Start a new node to replace them.
                            this.StartNodes(1);
                            Thread.Sleep(5000); //give the node time to register
                        }
                    }
//#endif
                }
                finally
                {
                    //_writingInfo = false;
                }

                Thread.Sleep(1000);
            }
        }

        internal void StartNodes(Int32 nodeCount)
        {
            //all nodes have quite a few games, let's spin up some more
            //this is a bit more tricky, we need to figure out which node folder has the latest version...
            var baseDirectory = Path.Combine(DirectoryHelper.RootDirectory, ".."); //go up one directory
            var currentChoice = new NodeChoice();

            foreach (var dir in Directory.GetDirectories(baseDirectory, "*Node*"))
            {
                var assemblyPath = Path.Combine(dir, "Werewolf Node.dll");
                if (!File.Exists(assemblyPath))
                    continue;

                var version = AssemblyName.GetAssemblyName(assemblyPath).Version;
                if (version > currentChoice.Version)
                {
                    var appHostName = OperatingSystem.IsWindows() ? "Werewolf Node.exe" : "Werewolf Node";
                    var appHostPath = Path.Combine(dir, appHostName);
                    currentChoice.Path = File.Exists(appHostPath) ? appHostPath : assemblyPath;
                    currentChoice.Version = version;
                }
            }

            if (String.IsNullOrWhiteSpace(currentChoice.Path))
                throw new ApplicationException("No node applications found");

            //now we have the most recent version, launch the nodes
            for (int i = 0; i < nodeCount; i++)
            {
                var startInfo = new ProcessStartInfo(currentChoice.Path)
                {
                    WorkingDirectory = Path.GetDirectoryName(currentChoice.Path)
                };
                if (Path.GetExtension(currentChoice.Path).Equals(".dll", StringComparison.OrdinalIgnoreCase))
                {
                    startInfo.FileName = "dotnet";
                    startInfo.ArgumentList.Add(currentChoice.Path);
                }
                Process.Start(startInfo);
            }
        }
    }    
}

