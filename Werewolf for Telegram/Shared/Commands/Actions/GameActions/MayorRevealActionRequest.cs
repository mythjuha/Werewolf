using System;

namespace Werewolf.Commands.Actions.GameActions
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

    public class MayorRevealActionResponseMessage : ActionResponseMessage<MayorRevealActionRequest, MayorRevealActionResponse>
    {

    }

    public class MayorRevealActionResponse : ActionResponse<MayorRevealActionRequest, MayorRevealActionResponseMessage>
    {

    }
}
