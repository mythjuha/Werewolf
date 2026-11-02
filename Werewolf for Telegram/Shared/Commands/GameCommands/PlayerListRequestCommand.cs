using System;

namespace Shared.Commands.GameCommands
{
    public class PlayerListRequestCommandCallback : NodeCallback
    {

    }

    public class PlayerListRequestCommand : NodeCommand<PlayerListRequestCommandCallback>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
    }
}
