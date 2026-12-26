using System;

namespace Werewolf.Commands.DevCommands
{
    public class LoadLanguageCommandMessage : NodeCommandMessage
    {
        public Boolean Reload { get; set; }
        public String Language { get; set; }
    }

    public class LoadLanguageCommand : NodeCommand<LoadLanguageCommandMessage>
    {
        public override Boolean InGroupOnly => true;
        public override Boolean DevOnly => true;

        public Boolean Reload { get; set; }
        public String Language { get; set; }

        public override LoadLanguageCommandMessage GetMessage()
        {
            var callback = base.GetMessage();
            callback.Reload = this.Reload;
            callback.Language = this.Language;
            return callback;
        }
    }
}
