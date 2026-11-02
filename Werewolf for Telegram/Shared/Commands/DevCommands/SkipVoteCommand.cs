using System;

namespace Shared.Commands.DevCommands
{
    public class SkipVoteCommandCallback : NodeCallback
    {
    }

    public class SkipVoteCommand : NodeCommand<SkipVoteCommandCallback>
    {
        public override Boolean InGroupOnly => true;
        public override Boolean DevOnly => true;
    }
}
