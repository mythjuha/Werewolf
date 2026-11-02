using System;

namespace Shared.Commands.Actions.GameActions.DayActions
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

    public class BlackSmithActionResponseCallback : NodeActionCallback<BlacksmithActionRequest>
    {

    }

    public class BlackSmithActionResponse : ActionResponse<BlacksmithActionRequest, BlackSmithActionResponseCallback>
    {

    }
}
