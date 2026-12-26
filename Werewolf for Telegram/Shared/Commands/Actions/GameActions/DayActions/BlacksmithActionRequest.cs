using System;

namespace Werewolf.Commands.Actions.GameActions.DayActions
{
    public class BlacksmithActionRequest : CommandActionRequest
    {
        public const String ActionId = "Blacksmith";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public BlacksmithActionRequest()
        {
        }

        public BlacksmithActionRequest(String commandText) : base(commandText)
        {
        }
    }

    public class BlackSmithActionResponseMessage : ActionResponseMessage<BlacksmithActionRequest, BlackSmithActionResponse>
    {

    }

    public class BlackSmithActionResponse : ActionResponse<BlacksmithActionRequest, BlackSmithActionResponseMessage>
    {

    }
}
