using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
{
    public class SerialKillerActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Kill";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public SerialKillerActionRequest()
        {
        }

        public SerialKillerActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class SerialKillerActionResponseMessage : ActionResponseMessage<SerialKillerActionRequest, SerialKillerActionResponse>
    {
    }

    public class SerialKillerActionResponse : ActionResponse<SerialKillerActionRequest, SerialKillerActionResponseMessage>
    {
    }
}
