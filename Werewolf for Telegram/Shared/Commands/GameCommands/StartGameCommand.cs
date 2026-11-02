using System;

namespace Shared.Commands.GameCommands
{
    public class StartGameCommandCallback : NodeCallback
    {
        public override CallBackDestination Destination { get; } = CallBackDestination.Node;

        public GameMode GameMode { get; set; } = GameMode.Normal;
        public Guid GameId { get; set; }
    }

    public class StartGameCommand : NodeCommand<StartGameCommandCallback>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;


        public GameMode GameMode { get; set; } = GameMode.Normal;

        public override StartGameCommandCallback GetCallback()
        {
            var callback =  base.GetCallback();
            callback.GameMode = this.GameMode;
            return callback;
        }
    }
}
