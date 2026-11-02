using System;
using System.Collections.Generic;

namespace Shared.Commands.Actions.GameActions.NightActions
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

    public class CultistHuntActionResponseCallback : NodeActionCallback<CultistHuntActionRequest>
    {
    }

    public class CultistHuntActionResponse : ActionResponse<CultistHuntActionRequest, CultistHuntActionResponseCallback>
    {
    }
}
