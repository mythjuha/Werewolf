using System;

namespace Shared.Commands.AdminCommands
{
    public class ValidateRolesCommand : GameCommand
    {
        public override Boolean InGroupOnly => true;
        public override Boolean GroupAdminOnly => true;
    }
}
