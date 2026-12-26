using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using TcpFramework;
using TcpFramework.Server;
using Werewolf.Control.Models;
using TcpData;
using Werewolf;
using Werewolf.Helpers;
using System.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Werewolf.Control.Helpers
{
    internal class TCP
    {
        public IConfiguration Configuration { get; }
        public Bot Bot { get; }
        public Control Control { get; }

        public SimpleTcpServer Server { get; }
        public SimpleTcpServer StatusServer { get; }

        public TCP(IConfiguration configuration, Control control, Bot bot)
        {
            this.Configuration = configuration;
            this.Control = control;
            this.Bot = bot;

            this.Server = new SimpleTcpServer { AutoTrimStrings = false };
            this.StatusServer = new SimpleTcpServer { AutoTrimStrings = false };
        }

        public void Initialize()
        {
            Server.ClientConnected += ServerOnClientConnected;
            Server.ClientDisconnected += ServerOnClientDisconnected;
            Server.DataReceived += ServerOnDataReceived;
            Server.DelimiterDataReceived += ServerOnDelimiterDataReceived;

            //new Thread(Ping).Start();
            Task.Run(Ping);

            //open up the status server 
            StatusServer.ClientConnected += StatusServerOnClientConnected;
            StatusServer.ClientDisconnected += StatusServerOnClientDisconnected;
            StatusServer.DataReceived += StatusServerOnDataReceived;
            StatusServer.DelimiterDataReceived += StatusServerOnDelimiterDataReceived;
        }

        private void StatusServerOnDelimiterDataReceived(object sender, Message message)
        {

        }

        private void StatusServerOnDataReceived(object sender, Message message)
        {
            try
            {
                var messages = message.MessageString.Split('\u0013');

                foreach (var msg in messages)
                {
                    if (String.IsNullOrWhiteSpace(msg) || String.IsNullOrWhiteSpace(msg.Replace("\0", "")))
                        continue;

                    using var document = JsonDocument.Parse(msg);

                    string t = document.RootElement.TryGetProperty("JType", out var typeProperty)
                        ? typeProperty.GetString()
                        : null;

                    var nodes = this.Bot.Nodes.ToList();

                    if (t != null)
                    {
                        //Console.WriteLine(t);
                        switch (t)
                        {
                            case "GetStatusInfo":
                                //web api is requesting current status
                                //Console.WriteLine("Getting Status");
                                var status = new StatusResponseInfo
                                {
                                    // TODO: Should this name be set? Doesn't seem to be used anywhere
                                    //BotName = this.Bot.Me.Username,

                                    MessagesProcPerSecond = Control.MessagesProcessed.FirstOrDefault(),
                                    MessagesPerSecondOut = Control.MessagesSent.FirstOrDefault(),
                                    MessagesPerSecondIn = Control.MessagesReceived.FirstOrDefault(),
                                    MaxGames = Control.MaxGames,
                                    MaxGamesTime = Control.MaxTime,

                                    Nodes = nodes.Select(n => new NodeResponseInfo
                                    {
                                        MessagesSent = n.MessagesSent,
                                        ClientId = n.ClientId,
                                        CurrentGames = n.CurrentGames,
                                        CurrentPlayers = n.CurrentPlayers,
                                        Games = n.Games.Select(x => new GameListInfo { GroupId = x.ChannelId, GroupName = x.ChannelName, NumPlayers = x.PlayerCount, PlayersAlive = x.Users.Count, State = x.State }).ToList(),
                                        ShuttingDown = n.ShuttingDown,
                                        Uptime = n.Uptime,
                                        Version = n.Version
                                    }).ToList(),

                                    NumGames = nodes.Sum(x => x.CurrentGames),
                                    NumPlayers = nodes.Sum(x => x.CurrentPlayers),
                                    Uptime = DateTime.UtcNow - this.Bot.StartTime,
                                    Status = this.Bot.CurrentStatus
                                };
                                message.Reply(JsonSerializer.Serialize(status));
                                break;
                            case "GetNodeInfo":
                                var gni = JsonSerializer.Deserialize<GetNodeInfo>(msg);
                                var node = nodes.FirstOrDefault(x => x.ClientId == gni.ClientId);
                                if (node == null)
                                {
                                    message.Reply("null");
                                    return;
                                }
                                var nodeInfo = new NodeResponseInfo
                                {
                                    MessagesSent = node.MessagesSent,
                                    ClientId = node.ClientId,
                                    CurrentGames = node.CurrentGames,
                                    CurrentPlayers = node.CurrentPlayers,
                                    Games = node.Games.Select(x => new GameListInfo { GroupId = x.ChannelId, GroupName = x.ChannelName, NumPlayers = x.PlayerCount, PlayersAlive = x.Users.Count, State = x.State }).ToList(),
                                    ShuttingDown = node.ShuttingDown,
                                    Uptime = node.Uptime,
                                    Version = node.Version
                                };
                                message.Reply(JsonSerializer.Serialize(nodeInfo));
                                break;

                            //case "GetGameInfo":
                            //    var ggi = JsonSerializer.Deserialize<GetGameInfo>(msg);
                            //    //get the node

                            //    var gamenode = this.Bot.Nodes.FirstOrDefault(x => x.ClientId == ggi.ClientId);
                            //    var game = gamenode?.GetGameInfo(ggi);

                            //    if (game == null)
                            //    {
                            //        message.Reply("null");
                            //        return;
                            //    }
                            //    var response = JsonSerializer.Serialize(game);
                            //    using (var sw = new StreamWriter(Path.Combine(this.Bot.RootDirectory, "..\\tcpadmin.log"), true))
                            //    {
                            //        sw.WriteLine("Control Replying to GetGameInfo with:\n" + response + "\n\n");
                            //    }

                            //    message.Reply(response);
                            //    break;
                            //case "StopNodeRequest":
                            //    var snr = JsonSerializer.Deserialize<StopNodeRequest>(msg);
                            //    this.Bot.Nodes.FirstOrDefault(x => x.ClientId == snr.ClientId)?.ShutDown();
                            //    break;
                            default:
                                message.Reply("null");
                                break;
                        }
                    }

                }
            }
            catch (Exception e)
            {
                // ignored
                while (e.InnerException != null)
                    e = e.InnerException;

                using (var sw = new StreamWriter(Path.Combine(DirectoryHelper.RootDirectory, "..", "Logs", "tcperror.log"), true))
                    sw.WriteLine(e.Message + "\n" + e.StackTrace + "\n");
            }
            finally
            {

            }
        }

        private static void StatusServerOnClientDisconnected(object sender, ConnectedClient connectedClient)
        {

        }

        private static void StatusServerOnClientConnected(object sender, ConnectedClient connectedClient)
        {

        }

        private async Task Ping()
        {
            while (this.Bot.Running)
            {
                try
                {
                    if (!StatusServer.IsStarted)
                        StatusServer.Start(IPAddress.Any, Convert.ToInt32(this.Configuration["AdminConnectionListenerPort"]));

                    //check server
                    if (!Server.IsStarted)
                        Server.Start(IPAddress.Any, Convert.ToInt32(this.Configuration["NodeConnectionListenerPort"]));

                    for (var i = this.Bot.Nodes.Count - 1; i >= 0; i--)
                    {
                        try
                        {
                            this.Bot.Nodes.ElementAt(i).Broadcast("ping", false);
                        }
                        catch (Exception)
                        {
                            await Task.Delay(2000);

                            var n = this.Bot.Nodes.ElementAt(i);

                            if (this.Bot.Nodes.Count(x => x.ClientId == n.ClientId) > 1)
                            {
                                n.Disconnect(false);
                            }
                            else
                            {
                                try
                                {
                                    n.Broadcast("ping", false);
                                }
                                catch (Exception)
                                {
                                    n.Disconnect();
                                }
                            }
                        }

                    }
                }
                catch
                {
                    // ignored
                }

                await Task.Delay(1000);
            }
        }

        private void ServerOnDelimiterDataReceived(object sender, Message message)
        {
            //MessageBox.Show(message.MessageString);
        }

        private void ServerOnDataReceived(object sender, Message message)
        {
            try
            {
                var messages = message.MessageString.Split('\u0013');

                foreach (var msg in messages)
                {
                    if (String.IsNullOrWhiteSpace(msg) || String.IsNullOrWhiteSpace(msg.Replace("\0", "")))
                        continue;

                    using var document = JsonDocument.Parse(msg);

                    string t = document.RootElement.TryGetProperty("JType", out var typeProperty)
                        ? typeProperty.GetString()
                        : null;
                    if (t != null)
                    {
                        Node node;

                        switch (t)
                        {
                            case "ClientRegistrationInfo":
                                var cri = JsonSerializer.Deserialize<ClientRegistrationInfo>(msg);
                                //validate the client
                                if (cri.Secret == Settings.TcpSecret)
                                {
                                    //we can register
                                    var n = new Node(this) { ClientId = cri.ClientId, TcpClient = message.TcpClient };
                                    this.Bot.Nodes.Add(n);
                                    this.Bot.NodeConnected(n);
                                    //n.Broadcast("Registered");
                                    Control.Log.LogInformation("Client registered: {cri.ClientId}");
                                }
                                break;
                            case "NodeInfo":
                                var ni = JsonSerializer.Deserialize<NodeInfo>(msg);

                                node = this.Bot.Nodes.FirstOrDefault(x => x.ClientId == ni.ClientId);

                                if (node == null)
                                {
                                    node = new Node(this) { ClientId = ni.ClientId, TcpClient = message.TcpClient };

                                    this.Bot.Nodes.Add(node);
                                    this.Bot.NodeConnected(node);
                                }

                                node.Games = ni.Games;
                                node.CurrentGames = ni.CurrentGames;
                                node.CurrentPlayers = ni.CurrentPlayers;
                                node.DuplicateGamesRemoved = ni.DuplicateGamesRemoved;
                                node.ThreadCount = ni.ThreadCount;
                                node.TotalGames = ni.TotalGames;
                                node.TotalPlayers = ni.TotalPlayers;
                                node.Uptime = ni.Uptime;
                                node.Version = ni.Version;
                                node.ShuttingDown = ni.ShuttingDown;

                                if (ni.Version.Contains("5984.20648"))
                                    node.ShuttingDown = true;

                                break;
                            //case "GameEndInfo":
                            //    var gei = JsonSerializer.Deserialize<GameEndInfo>(msg);
                            //    node = this.Bot.Nodes.FirstOrDefault(x => x.ClientId == gei.ClientId);
                            //    node?.EndGame(gei);
                            //    break;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Control.Log.LogError($"Error in message received: {e.Message}\n{message.MessageString}", e);
            }
        }

        private void ServerOnClientDisconnected(object sender, ConnectedClient tcpClient)
        {
            Control.Log.LogInformation($"Client disconnected: {tcpClient.Client.Client.Handle}");
        }

        private static void ServerOnClientConnected(object sender, ConnectedClient tcpClient)
        {
            Control.Log.LogInformation($"Client connected: {tcpClient.Client.Client.Handle} - {((IPEndPoint)tcpClient.Client.Client.RemoteEndPoint).Address}");
        }
    }
}
