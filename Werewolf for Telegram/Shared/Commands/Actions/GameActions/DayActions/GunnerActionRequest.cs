using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.DayActions
{
    public class GunnerActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Gunner";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public GunnerActionRequest()
        {
        }

        public GunnerActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class GunnerActionResponseMessage : ActionResponseMessage<GunnerActionRequest, GunnerActionResponse>
    {
    }

    public class GunnerActionResponse : ActionResponse<GunnerActionRequest, GunnerActionResponseMessage>
    {
    }
}
