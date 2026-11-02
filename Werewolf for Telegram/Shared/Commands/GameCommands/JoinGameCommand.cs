using System;

namespace Shared.Commands.GameCommands
{
    public class JoinGameCommandCallback : NodeCallback
    {

    }

    public class JoinGameCommand : NodeCommand<JoinGameCommandCallback>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
    }
}
