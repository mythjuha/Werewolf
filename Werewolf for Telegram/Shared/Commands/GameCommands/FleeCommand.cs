using System;

namespace Shared.Commands.GameCommands
{
    public class FleeCommandCallback : NodeCallback
    {

    }

    public class FleeCommand : NodeCommand<FleeCommandCallback>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
    }
}
