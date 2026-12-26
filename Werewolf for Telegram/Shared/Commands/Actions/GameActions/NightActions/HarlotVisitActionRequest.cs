using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
{
    public class HarlotVisitActionRequest : SelectionActionRequest
    {
        public const String ActionId = "HarlotVisit";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public HarlotVisitActionRequest()
        {
        }

        public HarlotVisitActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class HarlotVisitActionResponseMessage : ActionResponseMessage<HarlotVisitActionRequest, HarlotVisitActionResponse>
    {
    }

    public class HarlotVisitActionResponse : ActionResponse<HarlotVisitActionRequest, HarlotVisitActionResponseMessage>
    {
    }
}
