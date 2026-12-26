using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions
{
    public class CupidFirstPickActionRequest : SelectionActionRequest
    {
        public const String ActionId = "CupidFirstPick";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public CupidFirstPickActionRequest()
        {
        }

        public CupidFirstPickActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class CupidFirstPickActionResponseMessage : ActionResponseMessage<CupidFirstPickActionRequest, CupidFirstPickActionResponse>
    {
    }

    public class CupidFirstPickActionResponse : ActionResponse<CupidFirstPickActionRequest, CupidFirstPickActionResponseMessage>
    {
    }
}
