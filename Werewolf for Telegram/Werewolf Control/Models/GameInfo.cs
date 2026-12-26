using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Telegram.Bot.Types;
using Werewolf.Control.Helpers;
using System.Runtime.CompilerServices;
using Werewolf;
using TcpData;
using Werewolf.Interfaces;
using Werewolf.Commands.DevCommands;

namespace Werewolf.Control.Models
{
    public static class GameInfoExtensions
    {
        public static void LoadLanguage(this GameInfo gameInfo, string fileName)
        {

            var json = JsonSerializer.Serialize(new LoadLanguageCommandMessage { Channel = new() { PlatformId = gameInfo.ChannelId, Name = gameInfo.ChannelName }, Language = fileName });
            var n = StaticBot.Nodes.FirstOrDefault(x => x.ClientId == gameInfo.NodeId);
            n?.Broadcast(json);
        }
    }
}
