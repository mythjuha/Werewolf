using Werewolf.Helpers;
using System;

namespace Werewolf.Node
{
    internal partial class Game
    {
        public void LoadLanguage(String language, Boolean randomVariant = false, String fallbackLanguage = null)
        {
            this.Language = LanguageHelper.GetLanguage(language, randomVariant);

            if (fallbackLanguage != null)
                this.FallbackLanguage = LanguageHelper.GetLanguage(fallbackLanguage);

        }
    }
}
