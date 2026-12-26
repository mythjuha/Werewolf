using Werewolf.Interfaces;
using System;

namespace Werewolf.Commands.DevCommands
{
    public class StartNodesCommand : GameCommand
    {
        public override Boolean DevOnly => true;

        public Int32 NodeCount { get; }

        public StartNodesCommand(Int32 nodeCount)
        {
            this.NodeCount = nodeCount;
        }
    }
}
