using Microsoft.Extensions.Logging;
using Werewolf;
using Werewolf.Commands;
using Werewolf.Commands.DevCommands;
using Werewolf.Commands.GameCommands;
using Werewolf.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TcpData;
using Telegram.Bot.Types;
using Werewolf.Control.Extensions;
using Werewolf.Control.Helpers;

namespace Werewolf.Control.Models
{
    public class Node
    {
        internal TCP Tcp { get; }

        public TcpClient TcpClient { get; set; }
        public bool ShuttingDown { get; set; }
        public string ClientId { get; set; }
        public int CurrentGames { get; set; }
        public int TotalGames { get; set; }
        public int CurrentPlayers { get; set; }
        public int TotalPlayers { get; set; }
        public int ThreadCount { get; set; }
        public int DuplicateGamesRemoved { get; set; }
        public TimeSpan Uptime { get; set; }
        public HashSet<GameInfo> Games { get; set; } = new();
        public string Version { get; set; }
        public int MessagesSent { get; set; }

        internal Node(TCP tcp)
        {
            this.Tcp = tcp;
        }

        public void StartGame(StartGameCommand command, IGamePlatform platform)
        {
            var id = Guid.NewGuid();

            this.Games.Add(new GameInfo(id, platform, command.Channel, this.ClientId)
            {
                ChannelName = command.Channel.Name,
                Language = "English",
                Users = new HashSet<Int64> { command.User.PlatformId },
                State = GameState.Joining
            });

            var callback = command.GetMessage();
            callback.GameId = id;

            var info = JsonSerializer.Serialize(callback, callback.GetType());
            this.Broadcast(info);
        }

        //public void EndGame(GameEndInfo gei)
        //{
        //    CurrentGames--;
        //    CurrentPlayers -= gei.PlayerCount;
        //    Games.RemoveWhere(x => x.Channel.Id == gei.GroupId);
        //}

        //public void SendReply(Update update)
        //{
        //    var info = JsonSerializer.Serialize(new ReplyInfo {Update = update});
        //    this.Broadcast(info);
        //}

        public void ShutDown(Boolean kill = false)
        {
            this.ShuttingDown = true;
            
            this.Broadcast(JsonSerializer.Serialize(new StopNodeCommandMessage()
            {
                Kill = kill
            }));
        }

        //public void SendReply(CallbackQuery query, string gameid)
        //{
        //    var info = JsonSerializer.Serialize(new CallbackInfo {GameId = gameid, Data = query.Data, UserId = query.From.Id});
        //    this.Broadcast(info);
        //}

        //public GameInfo GetGameInfo(GetGameInfo ggi)
        //{
        //    try
        //    {
        //        return JsonSerializer.Deserialize<GameInfo>(this.WriteLineAndGetReply(JsonSerializer.Serialize(ggi)).MessageString);
        //    }
        //    catch
        //    {
        //        return null;
        //    }
        //}

        public void Broadcast(string message, bool catchError = true)
        {
            try
            {
                this.Tcp.Server.BroadcastLine(message, this.TcpClient);
            }
            catch (Exception e)
            {
                if (catchError)
                    Control.Log.LogError($"------------\nError sending broadcast!\n{e.Message}\n{message}\n------------", e);
                else throw;
            }
        }

        public TcpFramework.Message WriteLineAndGetReply(string message, bool catchError = true)
        {
            try
            {
                return this.Tcp.Server.WriteLineAndGetReply(message, TimeSpan.FromSeconds(30), this.TcpClient);
            }
            catch (Exception e)
            {
                if (catchError)
                    Control.Log.LogError($"------------\nError sending broadcast!\n{e.Message}\n{message}\n------------", e);
                else throw;
            }

            return null;
        }
    }
}
