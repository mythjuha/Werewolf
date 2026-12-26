using System;

namespace Werewolf.Commands.Actions.GameActions
{
    public class JoinGameAction: CommandActionRequest
    {
        public const String ActionId = "JoinGame";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public JoinGameAction(String commandText) : base(commandText)
        {
        }
    }
}
