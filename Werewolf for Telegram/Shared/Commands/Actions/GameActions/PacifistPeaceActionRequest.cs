using System;

namespace Werewolf.Commands.Actions.GameActions
{
    public class PacifistPeaceActionRequest : CommandActionRequest
    {
        public const String ActionId = "Pacifist";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public PacifistPeaceActionRequest()
        {
        }

        public PacifistPeaceActionRequest(String commandText) : base(commandText)
        {
        }
    }

    public class PacifistPeaceActionResponseMessage : ActionResponseMessage<PacifistPeaceActionRequest, PacifistPeaceActionResponse>
    {

    }

    public class PacifistPeaceActionResponse : ActionResponse<PacifistPeaceActionRequest, PacifistPeaceActionResponseMessage>
    {

    }
}
