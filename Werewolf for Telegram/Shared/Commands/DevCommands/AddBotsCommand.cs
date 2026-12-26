using System;

namespace Werewolf.Commands.DevCommands
{
    public class AddBotsCommand : GameCommand
    {
        public override Boolean DevOnly => true;

        public Int32? BotCount { get; }

        public AddBotsCommand(Int32? botCount = null)
        {
            this.BotCount = botCount;
        }
    }
}
