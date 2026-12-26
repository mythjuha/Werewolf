using Werewolf;
using Werewolf.Commands;

namespace TcpData
{
    public class NodeInfo
    {
        public String JType { get; set; } = "NodeInfo";
        public String? ClientId { get; set; }
        public Int32 CurrentGames { get; set; }
        public int TotalGames { get; set; }
        public int CurrentPlayers { get; set; }
        public int TotalPlayers { get; set; }
        public int ThreadCount { get; set; }
        public int DuplicateGamesRemoved { get; set; }
        public TimeSpan Uptime { get; set; }
        public HashSet<GameInfo> Games { get; set; } = new HashSet<GameInfo>();
        public String? Version { get; set; }
        public bool ShuttingDown { get; set; }
        public int MessagesSent { get; set; }

    }

    public class ClientRegistrationInfo
    {
        public String JType { get; set; } = "ClientRegistrationInfo";
        public String? ClientId { get; set; }
        public String Secret => Environment.MachineName.GetHashCode().ToString();
    }


    //public class UpdateNodeInfo
    //{
    //    public String JType { get; set; } = "UpdateNodeInfo";
    //    public bool Kill { get; set; } = false;
    //}

    //public class LoadLangInfo
    //{
    //    public String JType { get; set; } = "LoadLangInfo";
    //    public String? FileName { get; set; }
    //    public ChannelInfo? Channel { get; set; }
    //}

    //public class CallbackInfo
    //{
    //    public String JType { get; set; } = "CallbackInfo";
    //    //public CallbackQuery Query { get; set; }
    //    public String? GameId { get; set; }
    //    public String? Data { get; set; }
    //    public Int64 UserId { get; set; }
    //}


    //public class ReloadLangInfo
    //{
    //    public String JType { get; set; } = "ReloadLangInfo";
    //    public String? LangName { get; set; }
    //}
}
