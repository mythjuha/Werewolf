using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.DayActions
{
    public class PumpkinActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Pumpkin";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public PumpkinActionRequest()
        {
        }

        public PumpkinActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class PumpkinActionResponseMessage : ActionResponseMessage<PumpkinActionRequest, PumpkinActionResponse>
    {
    }

    public class PumpkinActionResponse : ActionResponse<PumpkinActionRequest, PumpkinActionResponseMessage>
    {
    }
}
