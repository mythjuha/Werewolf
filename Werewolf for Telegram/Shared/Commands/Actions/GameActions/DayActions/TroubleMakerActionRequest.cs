using System;

namespace Werewolf.Commands.Actions.GameActions.DayActions
{
    public class TroubleMakerActionRequest : CommandActionRequest
    {
        public const String ActionId = "TroubleMaker";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public TroubleMakerActionRequest()
        {
        }

        public TroubleMakerActionRequest(String commandText) : base(commandText)
        {
        }
    }

    public class TroubleMakerActionResponseMessage : ActionResponseMessage<TroubleMakerActionRequest, TroubleMakerActionResponse>
    {

    }

    public class TroubleMakerActionResponse : ActionResponse<TroubleMakerActionRequest, TroubleMakerActionResponseMessage>
    {

    }
}
