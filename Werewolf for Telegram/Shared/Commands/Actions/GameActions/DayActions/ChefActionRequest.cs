using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.DayActions
{
    public class ChefActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Chef";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public ChefActionRequest()
        {
        }

        public ChefActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class ChefActionResponseMessage : ActionResponseMessage<ChefActionRequest, ChefActionResponse>
    {
    }

    public class ChefActionResponse : ActionResponse<ChefActionRequest, ChefActionResponseMessage>
    {
    }
}
