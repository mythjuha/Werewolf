using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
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

    public class EatActionResponseMessage : ActionResponseMessage<EatActionRequest, EatActionResponse>
    {
        public EatActionResponseMessage() : base()
        {
        }
    }

    public class EatActionResponse : ActionResponse<EatActionRequest, EatActionResponseMessage>
    {
        public EatActionResponse() : base()
        {
        }
    }
}
