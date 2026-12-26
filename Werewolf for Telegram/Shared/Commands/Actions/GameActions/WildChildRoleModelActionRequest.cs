using System;
using System.Collections.Generic;

namespace Werewolf.Commands.Actions.GameActions
{
    public class WildChildRoleModelActionRequest : SelectionActionRequest
    {
        public const String ActionId = "RoleModel";
        public override String Id => ActionId;
        public override String Icon => "👋";

        public WildChildRoleModelActionRequest()
        {
        }

        public WildChildRoleModelActionRequest(IEnumerable<Option> options) : base(options)
        {
        }
    }

    public class WildChildRoleModelActionResponseMessage : ActionResponseMessage<WildChildRoleModelActionRequest, WildChildRoleModelActionResponse>
    {
    }

    public class WildChildRoleModelActionResponse : ActionResponse<WildChildRoleModelActionRequest, WildChildRoleModelActionResponseMessage>
    {
    }
}
