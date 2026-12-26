using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
{
    public class CultistHuntActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Hunt";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public CultistHuntActionRequest()
        {
        }

        public CultistHuntActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class CultistHuntActionResponseMessage : ActionResponseMessage<CultistHuntActionRequest, CultistHuntActionResponse>
    {
    }

    public class CultistHuntActionResponse : ActionResponse<CultistHuntActionRequest, CultistHuntActionResponseMessage>
    {
    }
}
