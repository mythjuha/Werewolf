using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Shared.Interfaces
{
    public interface IMessage
    {
        public Int32? Id { get; set; }
        public String Text { get; init; }
        public TextMode Mode { get; init; }
        public IMessageCommand[] Commands { get; init; }
    }

    public interface IMessageCommand
    {

    }

    public class GameMessage: IMessage
    {
        public Int32? Id { get; set; } = null;
        public required String Text { get; init; }

        public TextMode Mode { get; init; } = TextMode.PlainText;
        public IMessageCommand[] Commands { get; init; } = Array.Empty<IMessageCommand>();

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
