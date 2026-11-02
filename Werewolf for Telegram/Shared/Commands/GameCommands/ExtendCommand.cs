using System;

namespace Shared.Commands.GameCommands
{
    public class ExtendCommandCallback : NodeCallback
    {
        public Boolean IsAdmin { get; set; }
        public Int32 Seconds { get; set; }
    }

    public class ExtendCommand : NodeCommand<ExtendCommandCallback>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;

        public Int32? Seconds { get; set; }

        public override ExtendCommandCallback GetCallback()
        {
            if (this.Seconds == null)
                throw new ArgumentNullException(nameof(this.Seconds));

            var callback = base.GetCallback();
            callback.Seconds = this.Seconds.Value;
            return callback;
        }
    }
}
