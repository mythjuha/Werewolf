using System;

namespace Werewolf.Commands.GameCommands
{
    public class JoinGameCommandMessage : NodeCommandMessage
    {

    }

    public class JoinGameCommand : NodeCommand<JoinGameCommandMessage>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
    }
}
