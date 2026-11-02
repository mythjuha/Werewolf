using Shared.Interfaces;
using System;

namespace Shared.Commands.DevCommands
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
