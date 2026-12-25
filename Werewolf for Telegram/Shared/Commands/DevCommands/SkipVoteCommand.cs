using System;

namespace Shared.Commands.DevCommands
{
    public class SkipVoteCommandMessage : NodeCommandMessage
    {
    }

    public class SkipVoteCommand : NodeCommand<SkipVoteCommandMessage>
    {
        public override Boolean InGroupOnly => true;
        public override Boolean DevOnly => true;
    }
}
