using System;

namespace Werewolf.Commands.GameCommands
{
    public class ForceStartCommandMessage : NodeCommandMessage
    {

    }

    public class ForceStartCommand : NodeCommand<ForceStartCommandMessage>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
        public override Boolean GroupAdminOnly => true;
        public override Boolean AllowAnonymousAdmins => true;
    }
}
