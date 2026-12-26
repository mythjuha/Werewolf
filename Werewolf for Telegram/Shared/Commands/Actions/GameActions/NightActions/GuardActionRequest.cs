using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
{
    public class GuardActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Guard";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public GuardActionRequest()
        {
        }

        public GuardActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class GuardActionResponseMessage : ActionResponseMessage<GuardActionRequest, GuardActionResponse>
    {
    }

    public class GuardActionResponse : ActionResponse<GuardActionRequest, GuardActionResponseMessage>
    {
    }
}
