using System;
using System.Collections.Generic;

namespace Shared.Commands.Actions.GameActions.NightActions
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

    public class SnowWolfFreezeActionResponseCallback : NodeActionCallback<SnowWolfFreezeActionRequest>
    {
    }

    public class SnowWolfFreezeActionResponse : ActionResponse<SnowWolfFreezeActionRequest, SnowWolfFreezeActionResponseCallback>
    {
    }
}
