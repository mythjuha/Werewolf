using System;

namespace Werewolf.Commands.Actions.GameActions.DayActions
{
    public class SandmanActionRequest : CommandActionRequest
    {
        public const String ActionId = "Sandman";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public SandmanActionRequest()
        {
        }

        public SandmanActionRequest(String commandText) : base(commandText)
        {
        }
    }

    public class SandmanActionResponseMessage : ActionResponseMessage<SandmanActionRequest, SandmanActionResponse>
    {

    }

    public class SandmanActionResponse: ActionResponse<SandmanActionRequest, SandmanActionResponseMessage>
    {

    }
}
