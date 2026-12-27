using System;

namespace Werewolf.Commands.HelpCommands
{
    public class AboutCommandAction : CommandActionRequest
    {
        public const String ActionId = "About";
        public override String Id => ActionId;
        public override String Icon { get; }

        public AboutCommandAction(String roleName, String icon) : base(roleName)
        {
            this.Icon = icon;
        }
    }

    public class AboutCommand : GameCommand
    {
        public String RoleName { get; set; }

        public AboutCommand(String roleName)
        {
            this.RoleName = roleName;
        }
    }
}
