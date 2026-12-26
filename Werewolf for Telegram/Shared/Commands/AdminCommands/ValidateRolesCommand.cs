using System;

namespace Werewolf.Commands.AdminCommands
{
    public class ValidateRolesCommand : GameCommand
    {
        public override Boolean InGroupOnly => true;
        public override Boolean GroupAdminOnly => true;
    }
}
