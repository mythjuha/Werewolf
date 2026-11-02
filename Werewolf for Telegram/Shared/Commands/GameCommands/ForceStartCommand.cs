using System;

namespace Shared.Commands.GameCommands
{
    public class ForceStartCommandCallback : NodeCallback
    {

    }

    public class ForceStartCommand : NodeCommand<ForceStartCommandCallback>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
        public override Boolean GroupAdminOnly => true;
        public override Boolean AllowAnonymousAdmins => true;
    }
}
