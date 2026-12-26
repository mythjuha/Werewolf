using Werewolf.Enumerations;
using Werewolf.Interfaces;
using System.Diagnostics.CodeAnalysis;

namespace Werewolf.Discord.Model
{
    public class DiscordMessage : GameMessage
    {
        internal NetCord.Rest.RestMessage? Message { get; set; }

        [SetsRequiredMembers]
        public DiscordMessage(String text) :
            base(text)
        {
        }

        [SetsRequiredMembers]
        public DiscordMessage(String text, TextMode mode) :
            base(text, mode)
        {
        }

        [SetsRequiredMembers]
        public DiscordMessage(IMessage message)
        {
            this.Id = message.Id;
            this.Text = message.Text;
            this.Mode = message.Mode;
            this.Actions = message.Actions;
            this.ReplySource = message.ReplySource;
        }
    }
}
