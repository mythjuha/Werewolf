using System;
using System.Collections.Generic;

namespace Shared.Commands.Actions.GameActions.NightActions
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

    public class SerialKillerActionResponseCallback : NodeActionCallback<SerialKillerActionRequest>
    {
    }

    public class SerialKillerActionResponse : ActionResponse<SerialKillerActionRequest, SerialKillerActionResponseCallback>
    {
    }
}
