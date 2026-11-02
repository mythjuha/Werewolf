using System;

namespace Shared.Commands.DevCommands
{
    public class StopNodeCommandCallback : NodeCallback
    {
        public Boolean Kill { get; set; }
    }

    public class StopNodeCommand : NodeCommand<StopNodeCommandCallback>
    {
        public override Boolean GlobalAdminOnly => true;

        public String NodeId { get; set; }
        public Boolean Kill { get; set; }

        public override StopNodeCommandCallback GetCallback()
        {
            var callback = base.GetCallback();
            callback.Kill = this.Kill;
            return callback;
        }
    }
}
