using System;

namespace Shared.Commands.DevCommands
{
    public class KillGameCommandCallback : NodeCallback
    {
    }

    public class KillGameCommand : NodeCommand<KillGameCommandCallback>
    {
        public override Boolean InGroupOnly => true;
        public override Boolean DevOnly => true;
    }
}
