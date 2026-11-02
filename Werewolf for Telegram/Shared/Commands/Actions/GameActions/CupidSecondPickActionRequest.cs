using System;
using System.Collections.Generic;

namespace Shared.Commands.Actions.GameActions
{
    public class CupidSecondPickActionRequest : SelectionActionRequest
    {
        public const String ActionId = "CupidSecondPick";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public CupidSecondPickActionRequest()
        {
        }

        public CupidSecondPickActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class CupidSecondPickActionResponseCallback : NodeActionCallback<CupidSecondPickActionRequest>
    {
    }

    public class CupidSecondPickActionResponse : ActionResponse<CupidSecondPickActionRequest, CupidSecondPickActionResponseCallback>
    {
    }
}
