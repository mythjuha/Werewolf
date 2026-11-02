using Shared.Helpers;
using System;

namespace Werewolf_Node
{
    internal partial class Werewolf
    {
        public void LoadLanguage(String language, Boolean randomVariant = false, String fallbackLanguage = null)
        {
            this.Language = LanguageHelper.GetLanguage(language, randomVariant);

            if (fallbackLanguage != null)
                this.FallbackLanguage = LanguageHelper.GetLanguage(fallbackLanguage);

        }
    }
}
