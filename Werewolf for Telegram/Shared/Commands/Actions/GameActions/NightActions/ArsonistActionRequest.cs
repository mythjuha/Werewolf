using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
{
    public class ArsonistActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Arsonist";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public ArsonistActionRequest()
        {
        }

        public ArsonistActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class ArsonistActionResponseMessage : ActionResponseMessage<ArsonistActionRequest, ArsonistActionResponse>
    {
    }

    public class ArsonistActionResponse : ActionResponse<ArsonistActionRequest, ArsonistActionResponseMessage>
    {
    }
}
