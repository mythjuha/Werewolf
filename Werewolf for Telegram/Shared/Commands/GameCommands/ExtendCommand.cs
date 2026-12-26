using System;

namespace Werewolf.Commands.GameCommands
{
    public class ExtendCommandMessage : NodeCommandMessage
    {
        public Boolean IsAdmin { get; set; }
        public Int32 Seconds { get; set; }
    }

    public class ExtendCommand : NodeCommand<ExtendCommandMessage>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;

        public Int32? Seconds { get; set; }

        public override ExtendCommandMessage GetMessage()
        {
            if (this.Seconds == null)
                throw new ArgumentNullException(nameof(this.Seconds));

            var callback = base.GetMessage();
            callback.Seconds = this.Seconds.Value;
            return callback;
        }
    }
}
