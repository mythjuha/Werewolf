using System;
using System.Collections.Generic;

namespace Shared.Commands.Actions.GameActions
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

    public class DoppelgangerActionResponseCallback : NodeActionCallback<DoppelgangerActionRequest>
    {
    }

    public class DoppelgangerActionResponse : ActionResponse<DoppelgangerActionRequest, DoppelgangerActionResponseCallback>
    {
    }
}
