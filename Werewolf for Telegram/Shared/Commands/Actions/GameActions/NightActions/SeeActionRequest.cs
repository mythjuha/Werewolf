using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
{
    public class SeeActionRequest : SelectionActionRequest
    {
        public const String ActionId = "See";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public SeeActionRequest()
        {
        }

        public SeeActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class SeeActionResponseMessage : ActionResponseMessage<SeeActionRequest, SeeActionResponse>
    {
    }

    public class SeeActionResponse : ActionResponse<SeeActionRequest, SeeActionResponseMessage>
    {
    }
}
