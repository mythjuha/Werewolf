using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
{
    public class CultistConvertActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Convert";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public CultistConvertActionRequest()
        {
        }

        public CultistConvertActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class CultistConvertActionResponseMessage : ActionResponseMessage<CultistConvertActionRequest, CultistConvertActionResponse>
    {
    }

    public class CultistConvertActionResponse : ActionResponse<CultistConvertActionRequest, CultistConvertActionResponseMessage>
    {
    }
}
