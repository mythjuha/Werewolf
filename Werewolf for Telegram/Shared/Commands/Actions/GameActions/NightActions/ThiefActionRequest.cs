using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
{
    public class ThiefActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Thief";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public ThiefActionRequest()
        {
        }

        public ThiefActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class ThiefActionResponseMessage : ActionResponseMessage<ThiefActionRequest, ThiefActionResponse>
    {
    }

    public class ThiefActionResponse : ActionResponse<ThiefActionRequest, ThiefActionResponseMessage>
    {
    }
}
