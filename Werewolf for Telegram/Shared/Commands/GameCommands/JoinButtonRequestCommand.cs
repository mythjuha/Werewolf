using System;

namespace Werewolf.Commands.GameCommands
{
    public class JoinButtonRequestCommandMessage : NodeCommandMessage
    {

    }

    public class JoinButtonRequestCommand : NodeCommand<JoinButtonRequestCommandMessage>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
    }
}
