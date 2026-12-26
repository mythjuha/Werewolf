using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions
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

    public class CupidSecondPickActionResponseMessage : ActionResponseMessage<CupidSecondPickActionRequest, CupidSecondPickActionResponse>
    {
    }

    public class CupidSecondPickActionResponse : ActionResponse<CupidSecondPickActionRequest, CupidSecondPickActionResponseMessage>
    {
    }
}
