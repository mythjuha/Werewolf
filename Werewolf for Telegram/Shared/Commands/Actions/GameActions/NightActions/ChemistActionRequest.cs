using System;
using System.Collections.Generic;

namespace Shared.Commands.Actions.GameActions.NightActions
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

    public class ChemistActionResponseCallback : NodeActionCallback<ChemistActionRequest>
    {
    }

    public class ChemistActionResponse : ActionResponse<ChemistActionRequest, ChemistActionResponseCallback>
    {
    }
}
