using System;

namespace Werewolf.Commands.Actions.AdminActions
{
    public class ToggleRoleAction: CommandActionRequest
    {
        public const String ActionId = "ToggleRole";
        public override String Id => ActionId;
        public override String Icon { get; }

        public ToggleRoleAction(String roleName, String icon) : base(roleName)
        {
            this.Icon = icon;
        }
    }
}
