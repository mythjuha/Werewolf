using System;

namespace Werewolf.Commands.GameCommands
{
    public class NotifyNextGameAction : CommandActionRequest
    {
        public const String ActionId = "NotifyNextGame";
        public override String Id => ActionId;
        public override String Icon { get; }

        public NotifyNextGameAction(String commandText, String icon) : base(commandText)
        {
            this.Icon = icon;
        }
    }

    public class NotifyNextGameCommand : GameCommand
    {
        public override Boolean Blockable => true;
        public override Boolean InGroupOnly => true;

        public Boolean Cancel { get; set; }
    }
}
