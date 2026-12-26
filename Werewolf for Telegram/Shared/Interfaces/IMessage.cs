using Werewolf.Commands;
using Werewolf.Enumerations;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Werewolf.Interfaces
{
    public interface IMessage
    {
        public Int64? Id { get; set; }
        public String Text { get; set; }
        public TextMode Mode { get; set; }
        public ActionRequest[] Actions { get; set; }

        /// <summary>
        /// If the message is a reply to an action or command, this can hold the source. This can be used by platforms to modify how to reply to the action.
        /// </summary>
        public Object ReplySource { get; init; }
    }

    public class GameMessage: IMessage
    {
        public Int64? Id { get; set; } = null;
        public required String Text { get; set; }

        public TextMode Mode { get; set; } = TextMode.PlainText;
        public ActionRequest[] Actions { get; set; } = Array.Empty<ActionRequest>();
        public Object ReplySource { get; init; }

        /// <summary>
        /// Additional image to be shown with the message. Telegram uses .mp4 files, while discord only allows for .gif files except from whitelisted sites such as tenor or giphy.
        /// </summary>
        public String ImageUrl { get; init; } = null;

        /// <summary>
        /// Purpose of this property?
        /// </summary>
        public Boolean ShowPreview { get; init; } = true;

        public GameMessage()
        {
        }

        [SetsRequiredMembers]
        public GameMessage(String text)
        {
            this.Text = text;
        }

        [SetsRequiredMembers]
        public GameMessage(String text, [Required] TextMode mode)
        {
            this.Text = text;
            this.Mode = mode;
        }
    }
}
