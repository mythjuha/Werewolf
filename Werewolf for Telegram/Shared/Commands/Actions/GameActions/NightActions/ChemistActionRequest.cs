using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions.NightActions
{
    public class ChemistActionRequest : SelectionActionRequest
    {
        public const String ActionId = "Chemist";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public ChemistActionRequest()
        {
        }

        public ChemistActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class ChemistActionResponseMessage : ActionResponseMessage<ChemistActionRequest, ChemistActionResponse>
    {
    }

    public class ChemistActionResponse : ActionResponse<ChemistActionRequest, ChemistActionResponseMessage>
    {
    }
}
