using System;

namespace Werewolf.Commands.DevCommands
{
    public class TestCommand : GameCommand
    {
        public override Boolean DevOnly => true;
    }
}
