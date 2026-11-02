using System;
using System.Collections.Generic;

namespace Shared.Commands.Actions.GameActions.NightActions
{
    public class EatActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Eat";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public EatActionRequest()
        {
        }

        public EatActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class EatActionResponseCallback : NodeActionCallback<EatActionRequest>
    {
        public EatActionResponseCallback() : base()
        {
        }
    }

    public class EatActionResponse : ActionResponse<EatActionRequest, EatActionResponseCallback>
    {
        public EatActionResponse() : base()
        {
        }
    }
}
