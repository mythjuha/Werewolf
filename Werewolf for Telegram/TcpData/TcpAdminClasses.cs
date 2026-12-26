using Werewolf;

namespace TcpData
{
    //public class GetGameInfo
    //{
    //    public string JType { get; set; } = "GetGameInfo";
    //    public ChannelInfo Channel { get; set; }
    //    public string ClientId { get; set; }
    //}

    public class StatusResponseInfo
    {
        public String JType { get; set; } = "StatusResponseInfo";
        //public String? BotName { get; set; }
        public Int32 NumGames { get; set; }
        public Int32 NumPlayers { get; set; }
        public TimeSpan Uptime { get; set; }
        public List<NodeResponseInfo>? Nodes { get; set; }
        public Int64 MessagesProcPerSecond { get; set; }
        public Int64 MessagesPerSecondIn { get; set; }
        public Int64 MessagesPerSecondOut { get; set; }
        public String? Status { get; set; }
        public Int32 MaxGames { get; set; }
        public DateTime MaxGamesTime { get; set; }
    }

    public class NodeResponseInfo
    {
        public String JType { get; set; } = "NodeResponseInfo";
        public String? ClientId { get; set; }
        public Int32 CurrentGames { get; set; }
        public Int32 CurrentPlayers { get; set; }
        public TimeSpan Uptime { get; set; }
        public List<GameListInfo> Games { get; set; } = [];
        public String? Version { get; set; }
        public Boolean ShuttingDown { get; set; }
        public Int32 MessagesSent { get; set; }
    }

    public class GetNodeInfo
    {
        public String JType { get; set; } = "GetNodeInfo";
        public String? ClientId { get; set; }
    }
}
