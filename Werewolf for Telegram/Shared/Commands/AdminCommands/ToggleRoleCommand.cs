using System;

namespace Werewolf.Commands.AdminCommands
{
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
