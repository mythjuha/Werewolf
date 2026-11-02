using System;
using System.Collections.Generic;

namespace Shared.Commands.Actions.GameActions.NightActions
{
    public class EatMoreActionRequest : SelectionActionRequest
    {
        public const String ActionId = "EatMore";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public EatMoreActionRequest()
        {
        }

        public EatMoreActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class EatMoreActionResponseCallback : NodeActionCallback<EatMoreActionRequest>
    {
    }

    public class EatMoreActionResponse : ActionResponse<EatMoreActionRequest, EatMoreActionResponseCallback>
    {
    }
}
