using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions
{
    public class HunterLastShotRequest : SelectionActionRequest
    {
        public const String ActionId = "LastShot";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public HunterLastShotRequest()
        {
        }

        public HunterLastShotRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class HunterLastShotResponseMessage : NodeActionResponseMessage<HunterLastShotRequest>
    {
    }

    public class HunterLastShotResponse : ActionResponse<HunterLastShotRequest, HunterLastShotResponseMessage>
    {
    }
}
