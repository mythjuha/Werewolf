using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.DayActions
{
    public class DetectiveActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Detective";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public DetectiveActionRequest()
        {
        }

        public DetectiveActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class DetectiveActionResponseMessage : ActionResponseMessage<DetectiveActionRequest, DetectiveActionResponse>
    {
    }

    public class DetectiveActionResponse : ActionResponse<DetectiveActionRequest, DetectiveActionResponseMessage>
    {
    }
}
