using System;

namespace Shared.Commands.DevCommands
{
    public class LoadLanguageCommandCallback : NodeCallback
    {
        public Boolean Reload { get; set; }
        public String Language { get; set; }
    }

    public class LoadLanguageCommand : NodeCommand<LoadLanguageCommandCallback>
    {
        public override Boolean InGroupOnly => true;
        public override Boolean DevOnly => true;

        public Boolean Reload { get; set; }
        public String Language { get; set; }

        public override LoadLanguageCommandCallback GetCallback()
        {
            var callback = base.GetCallback();
            callback.Reload = this.Reload;
            callback.Language = this.Language;
            return callback;
        }
    }
}
