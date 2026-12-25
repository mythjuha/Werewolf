using System;

namespace Shared.Commands.DevCommands
{
    public class KillGameCommandMessage : NodeCommandMessage
    {
    }

    public class KillGameCommand : NodeCommand<KillGameCommandMessage>
    {
        public override Boolean InGroupOnly => true;
        public override Boolean DevOnly => true;
    }
}
