using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
{
    public class SnowWolfFreezeActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Freeze";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public SnowWolfFreezeActionRequest()
        {
        }

        public SnowWolfFreezeActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class SnowWolfFreezeActionResponseMessage : ActionResponseMessage<SnowWolfFreezeActionRequest, SnowWolfFreezeActionResponse>
    {
    }

    public class SnowWolfFreezeActionResponse : ActionResponse<SnowWolfFreezeActionRequest, SnowWolfFreezeActionResponseMessage>
    {
    }
}
