using Shared.Interfaces;
using System;

namespace Shared.Commands.AdminCommands
{
    public class SmiteCommandMessage : NodeCommandMessage
    {
        public UserInfo Target { get; set; }
    }

    public class SmiteCommand : NodeCommand<SmiteCommandMessage>
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;
        public override Boolean GroupAdminOnly => true;
        public override Boolean AllowAnonymousAdmins => true;

        public IUser Target { get; set; }
    }
}
