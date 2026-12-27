using System;

namespace Werewolf.Commands.AdminCommands
{
    public class ToggleRoleAction : CommandActionRequest
    {
        public const String ActionId = "ToggleRole";
        public override String Id => ActionId;
        public override String Icon { get; }

        public ToggleRoleAction(String roleName, String icon) : base(roleName)
        {
            this.Icon = icon;
        }
    }

    public class ToggleRoleCommand: GameCommand
    {
        public override Boolean InGroupOnly => true;
        public override Boolean GroupAdminOnly => true;

        /// <summary>
        /// Id (as string) or name of the role to toggle, or enableall / disableall
        /// </summary>
        public String RoleParameter { get; }

        public ToggleRoleCommand(String roleParameter)
        {
            this.RoleParameter = roleParameter;
        }
    }
}
