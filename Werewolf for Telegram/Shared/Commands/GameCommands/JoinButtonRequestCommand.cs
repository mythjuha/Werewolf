using System;

namespace Shared.Commands.GameCommands
{
    public class JoinButtonRequestCommandCallback : NodeCallback
    {

    }

    public class JoinButtonRequestCommand : NodeCommand<JoinButtonRequestCommandCallback>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
    }
}
