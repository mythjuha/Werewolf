using System;

namespace Werewolf.Commands.GameCommands
{
    public class PlayerListRequestCommandMessage : NodeCommandMessage
    {

    }

    public class PlayerListRequestCommand : NodeCommand<PlayerListRequestCommandMessage>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
    }
}
