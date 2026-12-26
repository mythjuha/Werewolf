using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions
{
    public class LynchActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Lynch";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public LynchActionRequest()
        {
        }

        public LynchActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class LynchActionResponseMessage : ActionResponseMessage<LynchActionRequest, LynchActionResponse>
    {
    }

    public class LynchActionResponse : ActionResponse<LynchActionRequest, LynchActionResponseMessage>
    {
    }
}
