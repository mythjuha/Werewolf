using System;

namespace Werewolf.Commands.GameCommands
{
    public class StartGameCommandMessage : NodeCommandMessage
    {
        public override NodeMessageDestination Destination { get; } = NodeMessageDestination.Node;

        public GameMode GameMode { get; set; } = GameMode.Normal;
        public Guid GameId { get; set; }
    }

    public class StartGameCommand : NodeCommand<StartGameCommandMessage>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;


        public GameMode GameMode { get; set; } = GameMode.Normal;

        public override StartGameCommandMessage GetMessage()
        {
            var callback =  base.GetMessage();
            callback.GameMode = this.GameMode;
            return callback;
        }
    }
}
