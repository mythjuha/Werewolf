using Werewolf.Commands;
using Werewolf.Interfaces;
using System.Text.Json.Serialization;

namespace Werewolf.Bot.Platform.TcpData
{
    [JsonDerivedType(typeof(TcpMessageRequest), "Request")]
    [JsonDerivedType(typeof(TcpMessageResponse), "Response")]
    internal class TcpMessage
    {
        public UserInfo? User { get; set; }
        public String? Text { get; set; }
    }

    internal class TcpMessageRequest: TcpMessage
    {
        public List<TcpMessageRequestAction> Actions { get; set; } = new();
    }

    internal class TcpMessageRequestAction
    {
        public String? JType { get; set; }
        public String? Data { get; set; }
    }

    internal class TcpMessageResponse : TcpMessage
    {
        public List<TcpMessageResponseAction> Responses { get; set; } = new();
    }

    internal class TcpMessageResponseAction
    {
        public TcpMessageRequestAction? Request { get; set; }
        public String? Response { get; set; }
    }
}
