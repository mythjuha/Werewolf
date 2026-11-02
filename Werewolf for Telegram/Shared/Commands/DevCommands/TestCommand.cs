using System;

namespace Shared.Commands.DevCommands
{
    public class TestCommand : GameCommand
    {
        public override Boolean DevOnly => true;
    }
}
