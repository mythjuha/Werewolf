using System;

namespace Werewolf.Commands.DevCommands
{
    public class StopNodeCommandMessage : NodeCommandMessage
    {
        public Boolean Kill { get; set; }
    }

    public class StopNodeCommand : NodeCommand<StopNodeCommandMessage>
    {
        public override Boolean GlobalAdminOnly => true;

        public String NodeId { get; set; }
        public Boolean Kill { get; set; }

        public override StopNodeCommandMessage GetMessage()
        {
            var callback = base.GetMessage();
            callback.Kill = this.Kill;
            return callback;
        }
    }
}
