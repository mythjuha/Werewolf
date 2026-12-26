using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions
{
    public class DoppelgangerActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Doppelganger";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public DoppelgangerActionRequest()
        {
        }

        public DoppelgangerActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class DoppelgangerActionResponseMessage : ActionResponseMessage<DoppelgangerActionRequest, DoppelgangerActionResponse>
    {
    }

    public class DoppelgangerActionResponse : ActionResponse<DoppelgangerActionRequest, DoppelgangerActionResponseMessage>
    {
    }
}
