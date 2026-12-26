using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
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

    public class EatMoreActionResponseMessage : ActionResponseMessage<EatMoreActionRequest, EatMoreActionResponse>
    {
    }

    public class EatMoreActionResponse : ActionResponse<EatMoreActionRequest, EatMoreActionResponseMessage>
    {
    }
}
