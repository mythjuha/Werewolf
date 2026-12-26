using System;

namespace Werewolf.Commands.GameCommands
{
    public class FleeCommandMessage : NodeCommandMessage
    {

    }

    public class FleeCommand : NodeCommand<FleeCommandMessage>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
    }
}
