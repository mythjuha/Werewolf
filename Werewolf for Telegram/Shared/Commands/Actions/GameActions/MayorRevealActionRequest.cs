using System;

namespace Shared.Commands.Actions.GameActions
{
    public class MayorRevealActionRequest : CommandActionRequest
    {
        public const String ActionId = "Mayor";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public MayorRevealActionRequest()
        {
        }

        public MayorRevealActionRequest(String commandText) : base(commandText)
        {
        }
    }

    public class MayorRevealActionResponseCallback : NodeActionCallback<MayorRevealActionRequest>
    {

    }

    public class MayorRevealActionResponse : ActionResponse<MayorRevealActionRequest, MayorRevealActionResponseCallback>
    {

    }
}
